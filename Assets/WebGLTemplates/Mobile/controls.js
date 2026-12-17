(() => {
  "use strict";

  const body = document.body;
  const safe = document.getElementById("safe");
  const stage = document.getElementById("stage");
  const pad = document.getElementById("pad");
  const zones = document.getElementById("zones");
  const discs = {};
  for (const id of ["left", "right", "jump-left", "jump-right", "pause", "level"]) discs[id] = document.getElementById(id);
  const settings = window.clownSettings;
  const options = settings.values;
  const intro = document.getElementById("intro");
  const enable = document.getElementById("enable-tilt");
  const recalibrate = document.getElementById("recalibrate");
  const status = document.getElementById("tilt-status");
  const pageControls = document.getElementById("page-controls");
  const toggle = document.getElementById("touch-toggle");
  const fullscreen = document.getElementById("fullscreen-toggle");
  const preferenceKey = "clown-unicycle.touchControls";
  const desktopPointer = window.matchMedia("(any-pointer: fine), (any-hover: hover)");
  const coarse = window.matchMedia("(pointer: coarse)");
  const portrait = window.matchMedia("(orientation: portrait)");
  const tilt = new TiltBalance(options, settings.realNow);
  const fingers = new Map();
  let preference = null;
  try {
    const saved = localStorage.getItem(preferenceKey);
    if (saved === "on" || saved === "off") preference = saved === "on";
  } catch {
    // Storage can be disabled in private or embedded browsing.
  }
  let touch = false;
  let keyboard = false;
  let blurred = false;
  let pressed = 0;
  let lastLean = 0;
  let pauseWanted = null;
  let editing = false;
  // Waiting for the player to mark their balance point before the tutorial.
  let leveling = false;

  // One text per tutorial step, matching the touch scheme in use.
  const lessons = [
    ["balance", "Tilt your phone left and right to balance"],
    ["ride", {
      buttons: "Hold Left or Right to ride",
      zones: "Hold the left or right side of the screen to ride",
      swipe: "Hold the left or right side of the screen to ride"
    }],
    ["both", "Now ride and tilt together"],
    ["jump", { buttons: "Tap Jump to leap", zones: "Tap above the line to jump", swipe: "Flick up anywhere to jump" }],
    ["ready", "You're ready! Tap Next to start"]
  ];
  let lesson = 0;
  let inLessons = false;

  function showLesson() {
    body.classList.toggle("lessons", inLessons);
    if (!inLessons) {
      delete body.dataset.lesson;
      return;
    }
    const [name, text] = lessons[Math.min(lesson, lessons.length - 1)];
    body.dataset.lesson = name;
    document.getElementById("lesson").textContent = text[options.scheme] ?? text;
  }

  // Default spots: move left on the left, move right on the right, Jump above.
  function defaultSpot(id, size, w, h, edge) {
    const side = id === "left" || id === "jump-left" ? edge + size / 2 : w - edge - size / 2;
    if (id === "pause" || id === "level") {
      const box = discs.pause;
      const below = id === "level" ? box.offsetHeight + 10 : 0;
      return [w - edge / 2 - box.offsetWidth / 2, edge / 2 + box.offsetHeight / 2 + below];
    }
    const bottom = h - edge - size / 2;
    return [side, id === "left" || id === "right" ? bottom : bottom - size * 1.2];
  }

  // Place the buttons, then give the 16:9 scene the largest space that keeps it
  // clear of them. With "overlay" on, or without buttons, it fills the screen.
  function fit() {
    const aspect = 16 / 9;
    const w = safe.clientWidth;
    const h = safe.clientHeight;
    const playing = touch && !portrait.matches && pad.offsetParent !== null;
    const withButtons = playing && options.scheme === "buttons";
    let best = null;
    const consider = (left, top, right, bottom) => {
      const size = Math.max(0, Math.min(w - left - right, (h - top - bottom) * aspect));
      if (best && size <= best.size) return;
      // Centre on the screen where that stays clear of the reserved edges.
      const x = Math.min(Math.max(left, (w - size) / 2), w - right - size);
      const y = Math.min(Math.max(top, (h - size / aspect) / 2), h - bottom - size / aspect);
      best = { size, x, y };
    };

    const corner = {
      x: pageControls.offsetLeft * 2 + pageControls.offsetWidth,
      y: pageControls.offsetTop * 2 + pageControls.offsetHeight
    };
    if (playing) {
      const size = Math.round(Math.min(
        Math.min(88, Math.max(48, Math.min(innerHeight * 0.18, innerWidth * 0.1))) * options.size / 100, h * 0.26));
      const edge = Math.min(26, Math.max(10, Math.min(innerWidth, innerHeight) * 0.035));
      pad.style.setProperty("--size", size + "px");
      let left = corner.x, right = 0, bottom = 0;
      for (const id in discs) {
        const disc = discs[id];
        if (!disc.offsetWidth) continue;
        const spot = options.positions[id];
        const [x, y] = spot ? [spot[0] * w, spot[1] * h] : defaultSpot(id, size, w, h, edge);
        const rx = disc.offsetWidth / 2;
        const ry = disc.offsetHeight / 2;
        const cx = Math.min(Math.max(x, rx), w - rx);
        const cy = Math.min(Math.max(y, ry), h - ry);
        disc.style.left = cx - rx + "px";
        disc.style.top = cy - ry + "px";
        // A button dragged into the middle is meant to sit on the picture.
        if (cx < w * 0.25) left = Math.max(left, cx + rx + 8);
        else if (cx > w * 0.75) right = Math.max(right, w - cx + rx + 8);
        if (id !== "pause" && id !== "level" && cy > h * 0.5) bottom = Math.max(bottom, h - cy + ry + 8);
      }
      if (!withButtons || options.overlay) consider(0, 0, 0, 0);
      else {
        consider(left, 0, right, 0);
        consider(corner.x, 0, corner.x, bottom);
      }
    } else {
      // Keep the corner buttons clear in whichever margin costs less.
      consider(corner.x, 0, 0, 0);
      consider(0, corner.y, 0, 0);
    }
    stage.style.width = best.size + "px";
    stage.style.height = best.size / aspect + "px";
    stage.style.left = best.x + "px";
    stage.style.top = best.y + "px";
  }

  // Each finger holds its own keys. The same key can be held by several.
  function held() {
    let keys = 0;
    for (const finger of fingers.values()) keys |= finger.keys;
    return keys;
  }

  function highlight() {
    const on = new Set();
    for (const finger of fingers.values()) {
      if (finger.element) on.add(finger.element);
      if (finger.over) on.add(finger.over);
    }
    for (const element of document.querySelectorAll("[data-key]")) element.classList.toggle("held", on.has(element));
    const keys = held();
    document.getElementById("zone-left").classList.toggle("held", !!(keys & 1));
    document.getElementById("zone-right").classList.toggle("held", !!(keys & 2));
  }

  function flashJump() {
    const zone = document.getElementById("zone-jump");
    zone.classList.remove("flash");
    void zone.offsetWidth;
    zone.classList.add("flash");
  }

  function accepts(event) {
    return touch && !portrait.matches && !editing && !leveling && event.button === 0;
  }

  function press(event) {
    if (!accepts(event)) return;
    event.preventDefault();
    const button = event.currentTarget;
    const key = Number(button.dataset.key);
    if (key === 64) pauseWanted = null;
    button.setPointerCapture(event.pointerId);
    if (!(held() & key)) pressed |= key;
    fingers.set(event.pointerId, { keys: key, element: button });
    highlight();
  }

  function pressZone(event) {
    const screen = body.dataset.screen;
    if (!accepts(event) || (screen !== "tutorial" && screen !== "playing")) return;
    event.preventDefault();
    zones.setPointerCapture(event.pointerId);
    const finger = { zone: true, keys: 0, armed: true, base: event.clientY, since: event.timeStamp, moved: event.timeStamp };
    if (options.scheme === "zones" && event.clientY < lineY()) {
      finger.above = true;
      pressed |= 16;
      flashJump();
    } else {
      steer(finger, event.clientX);
    }
    fingers.set(event.pointerId, finger);
    highlight();
  }

  // Zones are split over the whole screen, notch margins included.
  function playWidth() { return zones.clientWidth; }
  function lineY() { return zones.clientHeight * options.line / 100; }

  function steer(finger, x) {
    const middle = playWidth() / 2;
    // A resting thumb near the middle shouldn't flicker between directions.
    if (finger.keys && Math.abs(x - middle) < 16) return;
    const key = x < middle ? 1 : 2;
    if (finger.keys !== key && !(held() & key)) pressed |= key;
    finger.keys = key;
  }

  function slide(event) {
    const finger = fingers.get(event.pointerId);
    if (!finger) return;
    if (finger.zone) {
      if (options.scheme === "zones") {
        // Sliding up over the line jumps and keeps riding the same way.
        const line = lineY();
        if (!finger.above && event.clientY < line - 8) {
          finger.above = true;
          pressed |= 16;
          flashJump();
        } else if (finger.above && event.clientY > line + 8) {
          finger.above = false;
        }
        if (!finger.above) steer(finger, event.clientX);
      } else {
        steer(finger, event.clientX);
        flick(finger, event);
      }
      highlight();
    } else if (options.slide && (finger.keys & 3)) {
      // Roll the thumb from a move button onto Jump without letting go.
      const over = [discs["jump-left"], discs["jump-right"]].find(button => {
        const box = button.getBoundingClientRect();
        return box.width && event.clientX >= box.left && event.clientX <= box.right &&
          event.clientY >= box.top && event.clientY <= box.bottom;
      });
      if (over && !finger.over) pressed |= 16;
      finger.over = over;
      highlight();
    }
  }

  // A quick upward flick anywhere jumps. Slow drift of a resting thumb doesn't.
  function flick(finger, event) {
    const y = event.clientY;
    const time = event.timeStamp;
    const restart = () => { finger.armed = true; finger.base = y; finger.since = time; };
    if (!finger.armed) {
      // One jump per flick: wait for the thumb to dip back or rest.
      finger.top = Math.min(finger.top, y);
      if (y > finger.top + 8 || time - finger.moved > 150) restart();
    } else if (y >= finger.base || time - finger.since > 250) {
      restart();
    } else if (finger.base - y >= options.flick) {
      finger.armed = false;
      finger.top = y;
      pressed |= 16;
      flashJump();
    }
    finger.moved = time;
  }

  function release(event) {
    const finger = fingers.get(event.pointerId);
    if (!finger) return;
    fingers.delete(event.pointerId);
    if (event.type === "pointercancel") pressed &= ~(finger.keys & ~held());
    highlight();
  }

  function clear() {
    fingers.clear();
    highlight();
    pressed = lastLean = 0;
  }

  function reset() {
    clear();
    tilt.reset();
  }

  function sample(event) {
    if (!portrait.matches && !document.hidden && !blurred) tilt.update(event);
  }

  const sensor = window.DeviceOrientationEvent;
  let needsPermission = typeof sensor?.requestPermission === "function";
  let allowed = !!sensor && !needsPermission;
  if (!sensor) intro.querySelector("small").textContent = "Tilt unavailable. Use arrow keys to balance.";

  // Some touchscreen laptops report a coarse primary pointer. Require a mobile
  // browser as well, and opt hybrids and unknown devices out by default.
  const mobile = /Android|iPhone|iPad|iPod|Mobile/i.test(navigator.userAgent);

  function setInputMode() {
    touch = preference ?? (mobile && coarse.matches && !desktopPointer.matches && !keyboard);
    toggle.setAttribute("aria-pressed", String(touch));
    toggle.title = touch ? "Hide touch controls" : "Show touch controls";
    reset();
    body.classList.toggle("touch", touch);
    applyOptions();
    body.classList.toggle("needs-permission", touch && needsPermission);
    if (touch && allowed) {
      window.addEventListener("deviceorientation", sample);
    } else {
      window.removeEventListener("deviceorientation", sample);
    }
    fit();
  }

  // Reflect the settings that the stylesheet and layout depend on.
  function applyOptions() {
    body.dataset.scheme = options.scheme;
    body.dataset.jumps = options.jumps;
    body.classList.toggle("guides", options.guides);
    body.classList.toggle("show-meter", options.meter);
    pad.style.setProperty("--opacity", options.opacity / 100);
    zones.style.setProperty("--line", options.line + "%");
    showLesson();
    fit();
  }
  settings.onChange(applyOptions);

  // Safari requires this call in the click itself, before any asynchronous work.
  async function requestTilt() {
    enable.disabled = true;
    try {
      allowed = await sensor.requestPermission() === "granted";
    } catch (error) {
      console.warn("Tilt permission unavailable", error);
    }
    needsPermission = false;
    if (!allowed) intro.querySelector("small").textContent = "Tilt blocked. Use arrow keys to balance.";
    setInputMode();
  }
  enable.addEventListener("click", requestTilt);

  // Fullscreen the page body so both the canvas and the pads stay in view.
  // The inner #safe element keeps its notch insets even in the top layer.
  const enterFullscreen = body.requestFullscreen || body.webkitRequestFullscreen;
  const exitFullscreen = document.exitFullscreen || document.webkitExitFullscreen;
  const isIOS = /iPhone|iPad|iPod/i.test(navigator.userAgent) ||
    (navigator.platform === "MacIntel" && navigator.maxTouchPoints > 1);
  const hint = document.getElementById("fullscreen-hint");
  let hintTimeout;

  function showHint(message) {
    hint.textContent = message;
    clearTimeout(hintTimeout);
    hintTimeout = setTimeout(() => { hint.textContent = ""; }, 4000);
  }

  function isFullscreen() {
    return (document.fullscreenElement || document.webkitFullscreenElement) === body;
  }

  async function fullscreenChanged() {
    // Also runs on browser-initiated exits. Let the new viewport settle before
    // measuring. ResizeObserver handles any later changes to the safe area.
    requestAnimationFrame(fit);
    const active = isFullscreen();
    if (fullscreen.getAttribute("aria-pressed") === String(active)) return;
    fullscreen.setAttribute("aria-pressed", String(active));
    fullscreen.title = active ? "Exit fullscreen" : "Enter fullscreen";
    if (!mobile) return;
    try {
      if (active) await screen.orientation?.lock?.("landscape");
      else screen.orientation?.unlock?.();
    } catch {
      // The portrait prompt remains available where locking isn't supported.
    }
  }

  if (isIOS) {
    fullscreen.hidden = navigator.standalone || matchMedia("(display-mode: standalone)").matches;
    fullscreen.removeAttribute("aria-pressed");
    fullscreen.title = "Play fullscreen from the Home Screen";
    fullscreen.setAttribute("aria-label", fullscreen.title);
    fullscreen.addEventListener("click", () => showHint("In Safari, tap Share, then Add to Home Screen."));
  } else if (enterFullscreen && exitFullscreen) {
    document.addEventListener("fullscreenchange", fullscreenChanged);
    document.addEventListener("webkitfullscreenchange", fullscreenChanged);
    fullscreen.addEventListener("click", async () => {
      try {
        if (isFullscreen()) await exitFullscreen.call(document);
        else await enterFullscreen.call(body);
      } catch {
        showHint("Fullscreen is unavailable in this browser.");
      }
    });
  } else {
    fullscreen.hidden = true;
  }

  // Keep the page controls out of Unity's click-to-start and keyboard input.
  pageControls.addEventListener("pointerdown", event => event.preventDefault());
  pageControls.addEventListener("click", () => {
    document.getElementById("unity-canvas").focus({ preventScroll: true });
  });
  toggle.addEventListener("click", () => {
    preference = !touch;
    try {
      localStorage.setItem(preferenceKey, preference ? "on" : "off");
    } catch {
      // Retain the in-memory override for the rest of this page visit.
    }
    setInputMode();
    if (touch && needsPermission && body.dataset.screen && body.dataset.screen !== "title") {
      requestTilt();
    }
  });

  recalibrate.addEventListener("click", () => {
    status.textContent = tilt.setLevel() ? "Balance set." : "No tilt signal. Check motion permissions.";
  });

  // During play. Acts on touch down, since a click never comes while the other
  // thumb is holding the screen.
  discs.level.addEventListener("pointerdown", event => {
    if (!accepts(event)) return;
    event.preventDefault();
    const done = tilt.setLevel();
    showHint(done ? "Balance set." : "No tilt signal. Check motion permissions.");
    discs.level.classList.toggle("done", done);
    setTimeout(() => discs.level.classList.remove("done"), 900);
  });

  const levelPhone = document.getElementById("level-phone");
  const levelText = document.getElementById("level-text");
  const setLevel = document.getElementById("set-level");
  let levelDone = false;

  function setLeveling(on) {
    leveling = on;
    levelDone = false;
    body.classList.toggle("leveling", on);
    body.classList.remove("level-done");
    if (on) requestAnimationFrame(drawLevel);
  }

  // The drawn phone turns with the real one, so the player sees it responding.
  function drawLevel() {
    if (!leveling) return;
    if (!levelDone) {
      const signal = tilt.sample !== null;
      levelPhone.style.transform = `rotate(${signal ? tilt.sample.toFixed(1) : 0}deg)`;
      levelText.textContent = signal
        ? "Hold your phone the way you want to play. That's where the clown stands straight."
        : "No tilt signal. Check motion permissions in your browser.";
      setLevel.textContent = signal ? "Set balance" : "Continue";
    }
    requestAnimationFrame(drawLevel);
  }

  function finishLevel(event) {
    if (event.type === "pointerdown" && event.button !== 0) return;
    event.preventDefault();
    if (!leveling || levelDone) return;
    if (!tilt.setLevel()) {
      setLeveling(false);
      return;
    }
    levelDone = true;
    body.classList.add("level-done");
    levelPhone.style.transform = "rotate(0deg)";
    levelText.textContent = "Balance set!";
    setTimeout(() => setLeveling(false), 800);
  }
  setLevel.addEventListener("pointerdown", finishLevel);
  setLevel.addEventListener("click", finishLevel);

  for (const button of document.querySelectorAll("[data-key]")) {
    button.addEventListener("pointerdown", press);
  }
  zones.addEventListener("pointerdown", pressZone);
  window.addEventListener("pointermove", slide);
  window.addEventListener("pointerup", release);
  window.addEventListener("pointercancel", release);
  window.addEventListener("lostpointercapture", release);
  window.addEventListener("blur", () => { blurred = true; reset(); });
  window.addEventListener("focus", () => { blurred = false; });
  window.addEventListener("pagehide", reset);
  document.addEventListener("visibilitychange", reset);
  portrait.addListener(reset);
  if (screen.orientation?.addEventListener) screen.orientation.addEventListener("change", reset);
  else window.addEventListener("orientationchange", reset);
  window.addEventListener("resize", fit);
  if (window.ResizeObserver) new ResizeObserver(fit).observe(safe);

  function detectPointer() {
    if (preference === null) setInputMode();
  }
  coarse.addListener(detectPointer);
  desktopPointer.addListener(detectPointer);
  window.addEventListener("keydown", event => {
    // Keys typed in the settings bar never reach the game or the input mode.
    if (event.target.closest?.("#settings, #edit-bar") ||
        (event.target.closest?.("#page-controls") && (event.key === " " || event.key === "Enter"))) {
      event.stopImmediatePropagation();
      return;
    }
    if (preference === null && !keyboard) {
      keyboard = true;
      setInputMode();
    }
    // Keep the lesson in step when the keyboard, not Next, moves the tutorial on.
    if (!touch && event.key === " " && !event.repeat && body.dataset.screen === "tutorial") nextLesson();
    // With touch pinned on, VirtualKeys accepts only template presses on the
    // intro screens. Keep "press any key" working without dismissing the pad.
    const screen = body.dataset.screen;
    if (touch && !portrait.matches && !event.repeat && (screen === "title" || screen === "story")) {
      pressed |= Number(intro.dataset.key);
    }
  }, true);
  setInputMode();

  function nextLesson() {
    lesson++;
    showLesson();
  }

  const isPaused = () => body.dataset.screen === "paused";
  const canPause = () => ["tutorial", "playing", "finished", "paused"].includes(body.dataset.screen);

  // Unity polls once before gameplay Update. Latch short taps until that read.
  window.clownControls = {
    read() {
      // Unity ignores Pause in portrait, so a requested change waits for landscape.
      let escape = 0;
      if (pauseWanted !== null && !(touch && portrait.matches)) {
        if (canPause() && pauseWanted !== isPaused()) escape = 64;
        pauseWanted = null;
      }
      if (!touch) return escape << 8;
      if (portrait.matches) return (1 << 16) | (1 << 17);
      const screen = body.dataset.screen;
      if (leveling && screen === "tutorial") {
        pressed = 0;
        return (escape << 8) | (1 << 16);
      }
      if (screen === "tutorial" && (pressed & 32)) nextLesson();
      const active = screen === "tutorial" || screen === "playing";
      const balance = active ? tilt.read() : 0;
      const lean = active ? tilt.edge : 0;
      // A fresh press of any key restarts the clown after a fall. Balance pulses
      // aren't presses. Only a clear lean is, unless the player prefers a touch.
      if (options.restart === "tilt") pressed |= lean & ~lastLean;
      lastLean = lean;
      const state = held() | balance | ((pressed | escape) << 8) | (1 << 16);
      pressed = 0;
      return state;
    },

    show(screen) {
      const previous = body.dataset.screen;
      // Preserve held gameplay buttons across the last tutorial step.
      if (screen === "playing" && previous === "tutorial") {
        for (const [pointerId, finger] of fingers) {
          if (finger.element?.id === "next") release({ pointerId });
        }
      } else {
        clear();
      }
      if (screen === "paused") {
        status.textContent = tilt.sample === null
          ? "No tilt signal. Check motion permissions."
          : "Hold your phone the way you want to play, then tap Set balance.";
      } else if (previous !== "paused" && (screen === "tutorial" || screen === "playing")) {
        tilt.calibrate();
      }
      body.dataset.screen = screen;
      if (screen !== "paused" && !(screen === "tutorial" && previous === "paused")) {
        inLessons = screen === "tutorial";
        lesson = 0;
        setLeveling(inLessons);
        showLesson();
      }
      intro.querySelector("span").textContent = screen === "title" ? "Tap to start" : "Tap to continue";
      fit();
      if (screen === "playing" && previous !== "playing" && previous !== "paused") {
        body.classList.add("teach");
        setTimeout(() => body.classList.remove("teach"), 3500);
      }
      for (const listener of screenListeners) listener(screen);
    }
  };

  // For the settings bar.
  const screenListeners = [];
  window.clownUI = {
    tilt,
    discs,
    get paused() { return isPaused(); },
    get canPause() { return canPause(); },
    get touch() { return touch; },
    onScreen(listener) { screenListeners.push(listener); },
    setPaused(value) { pauseWanted = value; },
    setPanel(open) {
      body.classList.toggle("panel-open", open);
      clear();
      fit();
    },
    setEditing(on) {
      editing = on;
      body.classList.toggle("editing", on);
      clear();
      fit();
    },
    calibrate() {
      return tilt.setLevel();
    },
    showHint,
    fit
  };

  const prevent = event => {
    if (!event.target.closest?.("#settings")) event.preventDefault();
  };
  for (const type of ["contextmenu", "touchmove", "gesturestart", "gesturechange"]) {
    document.addEventListener(type, prevent, { passive: false });
  }
  document.addEventListener("wheel", event => {
    if (event.ctrlKey) event.preventDefault();
  }, { passive: false });
})();

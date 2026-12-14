(() => {
  "use strict";

  const body = document.body;
  const safe = document.getElementById("safe");
  const stage = document.getElementById("stage");
  const pad = document.getElementById("pad");
  const move = document.getElementById("move");
  const jump = document.getElementById("jump");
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
  const tilt = new TiltBalance();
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
  let held = 0;
  let pressed = 0;
  let lastBalance = 0;

  // Maximize the 16:9 scene inside the safe area. Reserve the smaller amount of
  // space needed for controls beside or below it. Never cover the playfield.
  function fit() {
    const aspect = 16 / 9;
    const w = safe.clientWidth;
    const h = safe.clientHeight;
    let width = w;
    let height = h;
    let left = 0;
    if (pad.offsetWidth && !portrait.matches) {
      const gap = pad.offsetLeft * 2;
      const sideWidth = w - move.offsetWidth - jump.offsetWidth - 2 * gap;
      const bottomHeight = h - jump.offsetHeight - gap;
      const sides = sideWidth >= bottomHeight * aspect;
      pad.classList.toggle("sides", sides);
      if (sides) {
        left = move.offsetWidth + gap;
        width = sideWidth;
      } else {
        height = bottomHeight;
      }
    }
    // The side layout already has a left gutter. Otherwise fit the actual
    // button group into whichever margin costs less of the 16:9 picture.
    let top = 0;
    if (!left) {
      const cornerWidth = pageControls.offsetLeft * 2 + pageControls.offsetWidth;
      const cornerHeight = pageControls.offsetTop * 2 + pageControls.offsetHeight;
      if (w - cornerWidth >= (height - cornerHeight) * aspect) {
        width -= cornerWidth;
        left = cornerWidth;
      } else {
        top = cornerHeight;
      }
    }
    const size = Math.max(0, Math.min(width, (height - top) * aspect));
    stage.style.width = size + "px";
    stage.style.height = size / aspect + "px";
    stage.style.left = Math.max(left, (w - size) / 2) + "px";
    stage.style.top = Math.max(top, (height - size / aspect) / 2) + "px";
  }

  function press(event) {
    if (!touch || portrait.matches || event.button !== 0) return;
    event.preventDefault();
    const button = event.currentTarget;
    button.setPointerCapture(event.pointerId);
    fingers.set(event.pointerId, button);
    const key = Number(button.dataset.key);
    if (!(held & key)) pressed |= key;
    held |= key;
    button.classList.add("held");
  }

  function release(event) {
    const button = fingers.get(event.pointerId);
    if (!button) return;
    fingers.delete(event.pointerId);
    // More than one finger may be holding the same button.
    for (const other of fingers.values()) {
      if (other === button) return;
    }
    const key = Number(button.dataset.key);
    button.classList.remove("held");
    held &= ~key;
    if (event.type === "pointercancel") pressed &= ~key;
  }

  function clear() {
    for (const button of fingers.values()) button.classList.remove("held");
    fingers.clear();
    held = pressed = lastBalance = 0;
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
    body.classList.toggle("needs-permission", touch && needsPermission);
    if (touch && allowed) {
      window.addEventListener("deviceorientation", sample);
    } else {
      window.removeEventListener("deviceorientation", sample);
    }
    fit();
  }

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
    tilt.calibrate();
    status.textContent = tilt.neutral === null
      ? "No tilt signal. Check motion permissions."
      : "Neutral position saved.";
  });

  for (const button of document.querySelectorAll("[data-key]")) {
    button.addEventListener("pointerdown", press);
  }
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
    if ((event.target === toggle || event.target === fullscreen) &&
        (event.key === " " || event.key === "Enter")) {
      event.stopImmediatePropagation();
      return;
    }
    if (preference === null && !keyboard) {
      keyboard = true;
      setInputMode();
    }
    // With touch pinned on, VirtualKeys accepts only template presses on the
    // intro screens. Keep "press any key" working without dismissing the pad.
    const screen = body.dataset.screen;
    if (touch && !portrait.matches && !event.repeat && (screen === "title" || screen === "story")) {
      pressed |= Number(intro.dataset.key);
    }
  }, true);
  setInputMode();

  // Unity polls once before gameplay Update. Latch short taps until that read.
  window.clownControls = {
    read() {
      if (!touch) return 0;
      if (portrait.matches) return (1 << 16) | (1 << 17);
      const screen = body.dataset.screen;
      const balance = screen === "tutorial" || screen === "playing" ? tilt.read() : 0;
      pressed |= balance & ~lastBalance;
      lastBalance = balance;
      const state = held | balance | (pressed << 8) | (1 << 16);
      pressed = 0;
      return state;
    },

    show(screen) {
      const previous = body.dataset.screen;
      // Preserve held gameplay buttons across the last tutorial step.
      if (screen === "playing" && previous === "tutorial") {
        for (const [pointerId, button] of fingers) {
          if (button.id === "next") release({ pointerId });
        }
      } else {
        clear();
      }
      if (screen === "paused") {
        status.textContent = tilt.sample === null
          ? "No tilt signal. Check motion permissions."
          : "Hold your phone at rest to recalibrate.";
      } else if (previous !== "paused" && (screen === "tutorial" || screen === "playing")) {
        tilt.calibrate();
      }
      body.dataset.screen = screen;
      intro.querySelector("span").textContent = screen === "title" ? "Tap to start" : "Tap to continue";
      fit();
    }
  };

  const prevent = event => event.preventDefault();
  for (const type of ["contextmenu", "touchmove", "gesturestart", "gesturechange"]) {
    document.addEventListener(type, prevent, { passive: false });
  }
  document.addEventListener("wheel", event => {
    if (event.ctrlKey) prevent(event);
  }, { passive: false });
})();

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
  const coarse = window.matchMedia("(pointer: coarse)");
  const portrait = window.matchMedia("(orientation: portrait)");
  const tilt = new TiltBalance();
  const fingers = new Map();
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
    const size = Math.max(0, Math.min(width, height * aspect));
    stage.style.width = size + "px";
    stage.style.height = size / aspect + "px";
    stage.style.left = Math.max(left, (w - size) / 2) + "px";
    stage.style.top = (height - size / aspect) / 2 + "px";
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

  function setInputMode() {
    touch = coarse.matches && !keyboard;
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
  enable.addEventListener("click", async () => {
    enable.disabled = true;
    try {
      allowed = await sensor.requestPermission() === "granted";
    } catch (error) {
      console.warn("Tilt permission unavailable", error);
    }
    needsPermission = false;
    if (!allowed) intro.querySelector("small").textContent = "Tilt blocked. Use arrow keys to balance.";
    setInputMode();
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
  coarse.addListener(setInputMode);
  // Primary pointer only. A touchscreen on a laptop does not imply phone UI.
  window.addEventListener("keydown", () => {
    keyboard = true;
    setInputMode();
  }, { capture: true, once: true });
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

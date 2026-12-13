(() => {
  "use strict";

  const safe = document.getElementById("safe");
  const stage = document.getElementById("stage");
  const touch = navigator.maxTouchPoints > 0 ||
    (navigator.maxTouchPoints === undefined && "ontouchstart" in window);
  const orientation = window.matchMedia("(orientation: portrait)");
  document.body.classList.toggle("touch", touch);

  // Keep the scene's 16:9 composition inside the safe area. Unity tracks the
  // canvas CSS size and manages the backing buffer at the configured pixel ratio.
  function fit() {
    const width = Math.min(safe.clientWidth, safe.clientHeight * 16 / 9);
    stage.style.width = width + "px";
    stage.style.height = width * 9 / 16 + "px";
  }
  fit();
  window.addEventListener("resize", fit);
  if (window.ResizeObserver) new ResizeObserver(fit).observe(safe);

  const fingers = new Map();
  let held = 0;
  let pressed = 0;

  function press(event) {
    if (orientation.matches || event.button !== 0) return;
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
    held = pressed = 0;
  }

  if (touch) {
    for (const button of document.querySelectorAll("[data-key]")) {
      button.addEventListener("pointerdown", press);
    }
    window.addEventListener("pointerup", release);
    window.addEventListener("pointercancel", release);
    window.addEventListener("lostpointercapture", release);
    window.addEventListener("blur", clear);
    window.addEventListener("pagehide", clear);
    document.addEventListener("visibilitychange", clear);
    orientation.addListener(clear);
  }

  // Unity polls once before gameplay Update. Latch short taps until that read.
  window.clownControls = {
    read() {
      if (!touch) return 0;
      const portrait = orientation.matches ? 1 << 17 : 0;
      const state = held | (pressed << 8) | (1 << 16) | portrait;
      pressed = 0;
      return state;
    },

    show(screen) {
      // Preserve held gameplay buttons across the last tutorial step.
      if (screen === "playing" && document.body.dataset.screen === "tutorial") {
        for (const [pointerId, button] of fingers) {
          if (button.id === "next") release({ pointerId });
        }
      } else {
        clear();
      }
      document.body.dataset.screen = screen;
      document.querySelector("#intro span").textContent =
        screen === "title" ? "Tap to start" : "Tap to continue";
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

// Settings bar, on-screen layout editor and tilt meter.
(() => {
  "use strict";

  const body = document.body;
  const panel = document.getElementById("settings");
  const opener = document.getElementById("settings-toggle");
  const editBar = document.getElementById("edit-bar");
  const countdown = document.getElementById("countdown");
  const gameMeter = document.getElementById("game-meter");
  const zones = document.getElementById("zones");
  const safe = document.getElementById("safe");
  const settings = window.clownSettings;
  const values = settings.values;
  const ui = window.clownUI;
  const refreshers = [];
  let resumeOnClose = false;
  let counting = 0;

  function make(tag, className, text) {
    const element = document.createElement(tag);
    if (className) element.className = className;
    if (text !== undefined) element.textContent = text;
    if (tag === "button") element.type = "button";
    return element;
  }

  function button(text, className, action) {
    const element = make("button", className, text);
    element.addEventListener("click", action);
    return element;
  }

  // ---- Rows -------------------------------------------------------------

  function row(label, hint, when) {
    const element = make("div", "row");
    const head = make("div", "row-head");
    head.append(make("span", "row-label", label));
    element.append(head);
    if (hint) element.append(make("p", "row-hint", hint));
    if (when) refreshers.push(() => { element.hidden = !when(); });
    return { element, head };
  }

  function slider(key, label, hint, format, step, when) {
    const { element, head } = row(label, hint, when);
    const output = make("output");
    head.append(output);
    const [, min, max] = settings.schema[key];
    const line = make("div", "slider");
    const track = make("div", "track");
    const input = make("input");
    input.type = "range";
    input.min = min;
    input.max = max;
    input.step = step;
    input.setAttribute("aria-label", label);
    const write = value => settings.set({ [key]: Math.round(value / step) * step });
    input.addEventListener("input", () => write(Number(input.value)));
    const nudge = direction => write(values[key] + direction * step);
    const less = button("−", "nudge", () => nudge(-1));
    const more = button("+", "nudge", () => nudge(1));
    less.setAttribute("aria-label", label + ": less");
    more.setAttribute("aria-label", label + ": more");

    // A finger that scrolls the bar must not drag a slider on its way, so the
    // value follows only a horizontal drag or a clean tap.
    let start = null;
    const point = event => {
      const box = input.getBoundingClientRect();
      write(min + Math.min(1, Math.max(0, (event.clientX - box.left - 12) / (box.width - 24))) * (max - min));
    };
    track.addEventListener("pointerdown", event => {
      if (event.button !== 0) return;
      start = { x: event.clientX, drag: false };
      track.setPointerCapture(event.pointerId);
    });
    track.addEventListener("pointermove", event => {
      if (!start) return;
      if (Math.abs(event.clientX - start.x) > 5) start.drag = true;
      if (start.drag) point(event);
    });
    track.addEventListener("pointerup", event => {
      if (start && !start.drag) point(event);
      start = null;
    });
    track.addEventListener("pointercancel", () => { start = null; });

    track.append(input);
    line.append(less, track, more);
    element.insertBefore(line, element.querySelector(".row-hint"));
    refreshers.push(() => {
      input.value = values[key];
      input.style.setProperty("--fill", (values[key] - min) / (max - min) * 100 + "%");
      output.textContent = format(values[key]);
    });
    return element;
  }

  function choice(key, label, hint, items, when) {
    const { element } = row(label, hint, when);
    const group = make("div", "segments");
    group.setAttribute("role", "group");
    group.setAttribute("aria-label", label);
    for (const [value, text] of items) {
      const item = button(text, "", () => settings.set({ [key]: value }));
      refreshers.push(() => item.setAttribute("aria-pressed", String(values[key] === value)));
      group.append(item);
    }
    element.insertBefore(group, element.querySelector(".row-hint"));
    return element;
  }

  function toggle(key, label, hint, when) {
    const { element, head } = row(label, hint, when);
    const item = button("", "switch", () => settings.set({ [key]: !values[key] }));
    item.setAttribute("role", "switch");
    item.setAttribute("aria-label", label);
    refreshers.push(() => item.setAttribute("aria-checked", String(values[key])));
    head.append(item);
    return element;
  }

  function wide(text, action, when, primary) {
    const element = button(text, primary ? "wide primary" : "wide", action);
    if (when) refreshers.push(() => { element.hidden = !when(); });
    return element;
  }

  // ---- Tilt meter ---------------------------------------------------------

  function meter(host) {
    const scale = make("div", "meter-scale");
    const reach = make("div", "meter-reach");
    const dead = make("div", "meter-dead");
    const force = make("div", "meter-force");
    const needle = make("div", "meter-needle");
    scale.append(reach, dead, make("div", "meter-zero"), needle);
    const bar = make("div", "meter-bar");
    bar.append(force);
    host.append(scale, bar);
    return () => {
      const { tilt } = ui;
      const gradual = values.response === "gradual";
      const span = Math.max(20, (gradual ? values.full : values.dead) * 1.35);
      const place = degrees => Math.min(50, degrees / span * 50);
      dead.style.left = 50 - place(values.dead) + "%";
      dead.style.right = dead.style.left;
      reach.style.left = 50 - place(gradual ? Math.max(values.full, values.dead + 1) : values.dead) + "%";
      reach.style.right = reach.style.left;
      needle.style.left = 50 + Math.max(-50, Math.min(50, tilt.value / span * 50)) + "%";
      host.classList.toggle("no-signal", tilt.sample === null);
      const level = tilt.sample === null ? 0 : tilt.level;
      force.style.left = level < 0 ? 50 + level * 50 + "%" : "50%";
      force.style.width = Math.abs(level) * 50 + "%";
      return level;
    };
  }

  const panelMeter = make("div", "meter");
  const drawPanelMeter = meter(panelMeter);
  const readout = make("p", "readout");
  const drawGameMeter = meter(gameMeter);
  gameMeter.addEventListener("click", calibrate);

  let looping = false;
  function loop() {
    const inGame = values.meter && ui.touch && ["tutorial", "playing"].includes(body.dataset.screen);
    if (panel.hidden && !inGame) {
      looping = false;
      return;
    }
    // While paused the game doesn't poll the tilt, so the meter does.
    if (!panel.hidden && !["tutorial", "playing"].includes(body.dataset.screen)) ui.tilt.advance();
    if (!panel.hidden) {
      const level = drawPanelMeter();
      const { tilt } = ui;
      readout.textContent = tilt.sample === null
        ? "No tilt signal"
        : `Tilt ${Math.abs(Math.round(tilt.value))}° · Push ${Math.abs(Math.round(level * 100))}%`;
    }
    if (inGame) drawGameMeter();
    requestAnimationFrame(loop);
  }
  function startLoop() {
    if (looping) return;
    looping = true;
    requestAnimationFrame(loop);
  }

  function calibrate() {
    ui.showHint(ui.calibrate() ? "Neutral position saved." : "No tilt signal");
  }

  // ---- Bar ------------------------------------------------------------------

  const head = make("div", "bar-head");
  const pages = {};
  function tab(id, text) {
    const item = button(text, "tab", () => show(id));
    const page = make("div", "page");
    pages[id] = { item, page };
    head.append(item);
    return page;
  }
  function show(id) {
    for (const key in pages) {
      pages[key].item.setAttribute("aria-pressed", String(key === id));
      pages[key].page.hidden = key !== id;
    }
  }

  const balance = tab("balance", "Balance");
  const controls = tab("controls", "Move & jump");
  const close = button("✕", "close", closePanel);
  close.setAttribute("aria-label", "Close and return to the game");
  head.append(close);

  const gradual = () => values.response === "gradual";
  const degrees = value => `${value}°`;
  const percent = value => `${value}%`;
  const ms = value => value ? `${value} ms` : "Off";

  const presetGroup = make("div", "segments");
  presetGroup.setAttribute("role", "group");
  presetGroup.setAttribute("aria-label", "Presets");
  for (const [name, text] of [["original", "Original"], ["gradual", "Gradual"], ["sharp", "Sharp"], ["calm", "Calm"]]) {
    const item = button(text, "", () => settings.preset(name));
    refreshers.push(() => item.setAttribute("aria-pressed", String(settings.activePreset() === name)));
    presetGroup.append(item);
  }
  const presetRow = row("Preset");
  presetRow.element.append(presetGroup);

  const balanceKeys = ["response", "full", "dead", "curve", "strength", "smooth", "predict", "drift",
    "invert", "restart", "speed", "meter"];
  balance.append(
    panelMeter, readout,
    wide("Set this as level", calibrate, null, true),
    presetRow.element,
    choice("response", "Response", "Gradual pushes harder the further you tilt. On/off gives the full push as soon as you leave the dead zone.",
      [["switch", "On/off"], ["gradual", "Gradual"]]),
    slider("full", "Full push at", "Lower is more sensitive", degrees, 1, gradual),
    slider("dead", "Dead zone", "Smaller tilts do nothing", degrees, 0.5),
    slider("curve", "Softness near level", "Higher makes small corrections weaker", value => value.toFixed(1), 0.1, gradual),
    slider("strength", "Push strength", "", percent, 5),
    slider("smooth", "Smoothing", "Higher is steadier but slower to react", ms, 5),
    slider("predict", "Anticipation", "Reacts to your hand's motion before it reaches the angle", ms, 10),
    slider("speed", "Game speed", "Slower gives you more time to correct", percent, 5),
    choice("drift", "Level follows your grip", "Corrects itself as your hands slowly shift",
      [["off", "Off"], ["slow", "Slow"], ["fast", "Fast"]]),
    choice("restart", "Restart after a fall", "", [["tilt", "Tilt or touch"], ["touch", "Touch only"]]),
    toggle("meter", "Show tilt meter in play", "Tap the meter to recalibrate"),
    toggle("invert", "Invert tilt"),
    wide("Reset balance settings", () => settings.reset(balanceKeys))
  );

  const scheme = name => () => values.scheme === name;
  const controlKeys = ["scheme", "size", "opacity", "jumps", "slide", "overlay", "line", "guides", "flick", "positions"];
  controls.append(
    choice("scheme", "Controls", "", [["buttons", "Buttons"], ["zones", "Zones"], ["swipe", "Swipe"]]),
  );
  for (const [name, text] of [
    ["buttons", "Left and Right at the sides of the screen, Jump above them."],
    ["zones", "No buttons. Below the line, hold the right or left side to ride that way. Touch above the line to jump, or slide your thumb over it to jump while riding."],
    ["swipe", "No buttons and no line. Hold the right or left side to ride, and flick up anywhere to jump."]
  ]) {
    const note = make("p", "row-hint scheme-hint", text);
    refreshers.push(() => { note.hidden = values.scheme !== name; });
    controls.append(note);
  }
  controls.append(
    wide("Move buttons", startEdit, scheme("buttons"), true),
    wide("Drag the jump line", startEdit, scheme("zones"), true),
    choice("jumps", "Jump button", "With both, your free thumb jumps while the other rides",
      [["left", "Left"], ["both", "Both sides"], ["right", "Right"]], scheme("buttons")),
    slider("size", "Button size", "", percent, 5, scheme("buttons")),
    slider("opacity", "Button opacity", "", percent, 5, scheme("buttons")),
    toggle("slide", "Slide to jump", "Slide from Left or Right onto Jump without lifting", scheme("buttons")),
    toggle("overlay", "Full-size picture", "A larger game with the buttons on top of it", scheme("buttons")),
    slider("line", "Jump area", "How much of the screen, from the top, jumps", percent, 1, scheme("zones")),
    slider("flick", "Flick length", "Short jumps easily, long avoids accidental jumps", value => `${value} px`, 2, scheme("swipe")),
    toggle("guides", "Show zones in play", "", () => values.scheme !== "buttons"),
    wide("Reset move & jump settings", () => settings.reset(controlKeys))
  );

  const foot = make("div", "bar-foot");
  const live = button("", "wide", () => {
    stopCountdown();
    ui.setPaused(!ui.paused);
  });
  const copy = button("Copy settings", "wide", async () => {
    try {
      await navigator.clipboard.writeText(JSON.stringify(values));
      copy.textContent = "Copied";
    } catch {
      copy.textContent = "Copy blocked";
    }
    setTimeout(() => { copy.textContent = "Copy settings"; }, 1800);
  });
  foot.append(live, copy);
  const scroll = make("div", "bar-scroll");
  scroll.append(balance, controls);
  panel.append(head, scroll, foot);

  function refresh() {
    for (const run of refreshers) run();
    live.hidden = !ui.canPause;
    live.textContent = ui.paused ? "▶ Run game" : "❚❚ Pause";
    if (values.meter) startLoop();
  }
  settings.onChange(refresh);
  ui.onScreen(refresh);

  // ---- Opening, closing and the resume countdown ------------------------------

  function openPanel() {
    stopCountdown();
    if (panel.hidden && ui.canPause) {
      // Reopening during a countdown is still "was playing".
      resumeOnClose = resumeOnClose || !ui.paused;
      ui.setPaused(true);
    }
    panel.hidden = false;
    opener.setAttribute("aria-expanded", "true");
    ui.setPanel(true);
    refresh();
    startLoop();
  }

  function closePanel() {
    panel.hidden = true;
    opener.setAttribute("aria-expanded", "false");
    ui.setPanel(false);
    if (resumeOnClose && ui.paused) startCountdown();
    else resumeOnClose = false;
    document.getElementById("unity-canvas").focus({ preventScroll: true });
  }

  // Closing the bar moves the phone. Leave a moment to level it again.
  function startCountdown() {
    let left = 3;
    body.classList.add("counting");
    const tick = () => {
      if (!left) {
        stopCountdown();
        resumeOnClose = false;
        ui.setPaused(false);
        return;
      }
      countdown.textContent = left--;
      counting = setTimeout(tick, 600);
    };
    tick();
  }
  function stopCountdown() {
    clearTimeout(counting);
    body.classList.remove("counting");
    countdown.textContent = "";
  }

  opener.addEventListener("click", () => panel.hidden ? openPanel() : closePanel());
  document.getElementById("open-settings").addEventListener("click", openPanel);

  // ---- Layout editor. Buttons move only here, never during play. ------------

  const editText = make("span", "edit-text");
  const smaller = button("−", "nudge", () => settings.set({ size: values.size - 10 }));
  const larger = button("+", "nudge", () => settings.set({ size: values.size + 10 }));
  smaller.setAttribute("aria-label", "Smaller buttons");
  larger.setAttribute("aria-label", "Larger buttons");
  editBar.append(
    editText, smaller, larger,
    button("Reset", "edit-action", () => settings.reset(values.scheme === "zones" ? ["line"] : ["positions", "size"])),
    button("Done", "edit-action primary", stopEdit)
  );
  editBar.hidden = true;

  function startEdit() {
    if (!ui.touch) {
      ui.showHint("Turn on touch controls first.");
      return;
    }
    panel.hidden = true;
    ui.setPanel(false);
    const line = values.scheme === "zones";
    editText.textContent = line ? "Drag the line up or down" : "Drag each button where you want it";
    smaller.hidden = larger.hidden = line;
    editBar.hidden = false;
    ui.setEditing(true);
  }

  function stopEdit() {
    editBar.hidden = true;
    ui.setEditing(false);
    panel.hidden = false;
    ui.setPanel(true);
    refresh();
    startLoop();
  }

  for (const id in ui.discs) {
    const disc = ui.discs[id];
    let grip = null;
    disc.addEventListener("pointerdown", event => {
      if (!body.classList.contains("editing") || event.button !== 0) return;
      event.preventDefault();
      disc.setPointerCapture(event.pointerId);
      grip = { id: event.pointerId, dx: event.clientX - disc.offsetLeft, dy: event.clientY - disc.offsetTop };
      disc.classList.add("dragging");
    });
    disc.addEventListener("pointermove", event => {
      if (!grip || event.pointerId !== grip.id) return;
      const limit = (value, most) => Math.min(Math.max(value, 0), most);
      disc.style.left = limit(event.clientX - grip.dx, safe.clientWidth - disc.offsetWidth) + "px";
      disc.style.top = limit(event.clientY - grip.dy, safe.clientHeight - disc.offsetHeight) + "px";
    });
    const drop = event => {
      if (!grip || event.pointerId !== grip.id) return;
      grip = null;
      disc.classList.remove("dragging");
      settings.set({
        positions: {
          ...values.positions,
          [id]: [
            (disc.offsetLeft + disc.offsetWidth / 2) / safe.clientWidth,
            (disc.offsetTop + disc.offsetHeight / 2) / safe.clientHeight
          ]
        }
      });
    };
    disc.addEventListener("pointerup", drop);
    disc.addEventListener("pointercancel", drop);
  }

  let lineFinger = null;
  const moveLine = event => settings.set({ line: Math.round(event.clientY / zones.clientHeight * 100) });
  zones.addEventListener("pointerdown", event => {
    if (!body.classList.contains("editing") || values.scheme !== "zones" || event.button !== 0) return;
    lineFinger = event.pointerId;
    zones.setPointerCapture(event.pointerId);
    moveLine(event);
  });
  zones.addEventListener("pointermove", event => {
    if (event.pointerId === lineFinger) moveLine(event);
  });
  for (const type of ["pointerup", "pointercancel"]) {
    zones.addEventListener(type, event => { if (event.pointerId === lineFinger) lineFinger = null; });
  }

  show("balance");
  refresh();
})();

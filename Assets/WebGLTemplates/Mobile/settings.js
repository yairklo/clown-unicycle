// Player-tunable values, saved on the device. The defaults are the "gradual"
// tilt preset and the swipe scheme.
(() => {
  "use strict";

  const storageKey = "clown-unicycle.settings";
  const version = 2;

  // [default, min, max] for numbers, [default, ...choices] for text, or a boolean.
  const schema = {
    response: ["gradual", "switch", "gradual"],
    full: [16, 4, 45],        // degrees of tilt that give full force (gradual)
    dead: [2, 0, 12],         // degrees around neutral that do nothing
    curve: [1.2, 0.5, 2.5],   // >1 is gentler near neutral (gradual)
    strength: [100, 20, 100], // percent of the game's balancing force
    smooth: [50, 0, 300],     // ms of sensor smoothing
    predict: [40, 0, 250],     // ms of looking ahead along the current motion
    drift: ["off", "off", "slow", "fast"],
    invert: false,
    restart: ["tilt", "tilt", "touch"],
    speed: [100, 50, 120],    // percent of real time
    meter: false,

    scheme: ["swipe", "buttons", "zones", "swipe"],
    size: [100, 70, 150],
    opacity: [87, 20, 100],
    jumps: ["both", "both", "right", "left"],
    slide: true,              // thumb sliding from a move button onto Jump
    overlay: false,           // full-size picture behind the controls
    line: [45, 15, 85],       // jump line, percent of screen height from the top
    guides: true,
    flick: [36, 16, 110]      // px of upward flick that count as a jump
  };
  const defaults = {};
  for (const key in schema) defaults[key] = Array.isArray(schema[key]) ? schema[key][0] : schema[key];

  const presets = {
    original: { response: "switch", dead: 5, strength: 100, smooth: 65, predict: 0 },
    gradual: { response: "gradual", dead: 2, full: 16, curve: 1.2, strength: 100, smooth: 50, predict: 40 },
    sharp: { response: "gradual", dead: 1, full: 9, curve: 1, strength: 100, smooth: 30, predict: 60 },
    calm: { response: "gradual", dead: 3, full: 28, curve: 1.4, strength: 100, smooth: 90, predict: 0 }
  };

  function clean(key, value) {
    const rule = schema[key];
    if (typeof rule === "boolean") return typeof value === "boolean" ? value : rule;
    if (typeof rule[0] === "number") {
      return Number.isFinite(value) ? Math.min(rule[2], Math.max(rule[1], value)) : rule[0];
    }
    return rule.indexOf(value, 1) > 0 ? value : rule[0];
  }

  // Button centres the player dragged, as fractions of the safe area.
  function cleanPositions(value) {
    const result = {};
    for (const id of ["left", "right", "jump-left", "jump-right", "pause", "level"]) {
      const spot = value?.[id];
      if (Array.isArray(spot) && spot.length === 2 && spot.every(n => Number.isFinite(n) && n >= 0 && n <= 1)) {
        result[id] = [spot[0], spot[1]];
      }
    }
    return result;
  }

  const values = { ...defaults, positions: {} };
  const listeners = [];

  function load(source) {
    if (!source || typeof source !== "object") return;
    for (const key in schema) if (key in source) values[key] = clean(key, source[key]);
    if ("positions" in source) values.positions = cleanPositions(source.positions);
  }

  function changed() {
    try {
      localStorage.setItem(storageKey, JSON.stringify({ ...values, version }));
    } catch {
      // Private browsing: keep the values for this visit only.
    }
    for (const listener of listeners) listener(values);
  }

  // The first version saved every value, so an untouched original tilt or button
  // scheme in it is the old default, not a choice. Let the new defaults apply.
  function upgrade(saved) {
    if (!saved || typeof saved !== "object" || saved.version >= version) return saved;
    const kept = { ...saved };
    if (Object.keys(presets.original).every(key => saved[key] === presets.original[key])) {
      for (const key in presets.gradual) delete kept[key];
    }
    if (saved.scheme === "buttons") delete kept.scheme;
    return kept;
  }

  try {
    load(upgrade(JSON.parse(localStorage.getItem(storageKey))));
  } catch {
    // Missing or damaged storage falls back to the defaults.
  }

  // Unity reads performance.now() for every frame, so a scaled clock slows the
  // whole game. realNow keeps true time for the sensor filter.
  const realNow = performance.now.bind(performance);
  let rate = 1;
  let realBase = realNow();
  let gameBase = realBase;
  performance.now = () => gameBase + (realNow() - realBase) * rate;
  function applySpeed() {
    gameBase = performance.now();
    realBase = realNow();
    rate = values.speed / 100;
  }
  applySpeed();
  listeners.push(applySpeed);

  window.clownSettings = {
    values,
    schema,
    realNow,
    set(patch) {
      load(patch);
      changed();
    },
    reset(keys) {
      const patch = {};
      for (const key of keys) patch[key] = key === "positions" ? {} : defaults[key];
      load(patch);
      changed();
    },
    preset(name) {
      load(presets[name]);
      changed();
    },
    activePreset() {
      return Object.keys(presets).find(name =>
        Object.keys(presets[name]).every(key => presets[name][key] === values[key]));
    },
    onChange(listener) {
      listeners.push(listener);
    }
  };
})();

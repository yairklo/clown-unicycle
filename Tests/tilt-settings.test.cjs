// Run with node --test Tests/. Covers the values exposed in the settings bar.
const test = require("node:test");
const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const vm = require("node:vm");

const template = file => fs.readFileSync(path.join(__dirname, "../Assets/WebGLTemplates/Mobile", file), "utf8");
const base = {
  response: "gradual", full: 20, dead: 0, curve: 1, strength: 100,
  smooth: 0, predict: 0, drift: "off", invert: false
};

function phone(patch) {
  let now = 0;
  const context = { screen: { orientation: { angle: 90 } }, window: {}, options: { ...base, ...patch }, now: () => now };
  const tilt = vm.runInNewContext(template("tilt.js") + "\nnew TiltBalance(options, now)", context);
  tilt.update({ beta: 0 });
  return {
    tilt,
    // Share of frames that hold an arrow: positive right, negative left.
    share(beta, frames = 600, step = 1000 / 60) {
      let sum = 0;
      for (let i = 0; i < frames; i++) {
        tilt.update({ beta });
        now += step;
        const key = tilt.read();
        sum += key === 8 ? 1 : key === 4 ? -1 : 0;
      }
      return sum / frames;
    }
  };
}
const near = (actual, expected) => assert.ok(Math.abs(actual - expected) < 0.01, `${actual} is not ${expected}`);

test("gradual force follows the angle and saturates", () => {
  for (const [beta, force] of [[0, 0], [5, 0.25], [10, 0.5], [-10, -0.5], [20, 1], [40, 1]]) {
    near(phone().share(beta), force);
  }
});

test("dead zone, curve, strength and inversion shape the force", () => {
  near(phone({ dead: 4 }).share(3.9), 0);
  near(phone({ dead: 4 }).share(12), 0.5);
  near(phone({ curve: 2 }).share(10), 0.25);
  near(phone({ strength: 40 }).share(30), 0.4);
  near(phone({ response: "switch", dead: 5, strength: 50 }).share(9), 0.5);
  near(phone({ invert: true }).share(10), -0.5);
});

test("anticipation leads the motion and a drifting grip recentres", () => {
  const lead = phone({ predict: 100 });
  lead.share(4, 3);
  assert.ok(lead.tilt.value > 4);
  const drift = phone({ drift: "fast" });
  drift.share(6, 60 * 90);
  assert.ok(Math.abs(drift.tilt.value) < 0.1);
});

test("partial force never counts as a deliberate restart", () => {
  const gentle = phone();
  gentle.share(4);
  assert.equal(gentle.tilt.edge, 0);
  gentle.share(8);
  assert.equal(gentle.tilt.edge, 8);
});

function settings(saved) {
  let real = 0;
  let stored = saved;
  const window = {};
  const performance = { now: () => real };
  const localStorage = { getItem: () => stored, setItem: (key, value) => { stored = value; } };
  vm.runInNewContext(template("settings.js"), { window, performance, localStorage });
  return { settings: window.clownSettings, performance, advance: ms => { real += ms; }, stored: () => JSON.parse(stored) };
}

test("damaged or out-of-range saved settings are repaired", () => {
  assert.equal(settings("{broken").settings.values.response, "gradual");
  const { values } = settings(JSON.stringify({
    full: 900, dead: "x", scheme: "constructor", slide: 1, positions: { left: [0.2, 0.5], right: [5, 0], other: [0, 0] }
  })).settings;
  assert.equal(values.full, 45);
  assert.equal(values.dead, 2);
  assert.equal(values.scheme, "swipe");
  assert.equal(values.slide, true);
  assert.equal(JSON.stringify(values.positions), '{"left":[0.2,0.5]}');
});

test("game speed scales Unity's clock without a jump, and settings persist", () => {
  const box = settings(null);
  box.advance(1000);
  assert.equal(box.performance.now(), 1000);
  box.settings.set({ speed: 50 });
  assert.equal(box.performance.now(), 1000);
  box.advance(1000);
  assert.equal(box.performance.now(), 1500);
  assert.equal(box.settings.realNow(), 2000);
  assert.equal(box.stored().speed, 50);
  box.settings.preset("gradual");
  assert.equal(box.settings.activePreset(), "gradual");
});

test("gradual and swipe are the defaults, also for untouched first-version settings", () => {
  const fresh = settings(null).settings;
  assert.equal(fresh.activePreset(), "gradual");
  assert.equal(fresh.values.scheme, "swipe");

  const original = { response: "switch", dead: 5, full: 18, curve: 1.2, strength: 100, smooth: 65, predict: 0 };
  const old = settings(JSON.stringify({ ...original, scheme: "buttons", size: 120 })).settings;
  assert.equal(old.activePreset(), "gradual");
  assert.equal(old.values.scheme, "swipe");
  assert.equal(old.values.size, 120);

  const tuned = settings(JSON.stringify({ ...original, dead: 7, scheme: "zones" })).settings.values;
  assert.equal(tuned.response, "switch");
  assert.equal(tuned.dead, 7);
  assert.equal(tuned.scheme, "zones");

  const chosen = settings(null);
  chosen.settings.set({ scheme: "buttons" });
  chosen.settings.preset("original");
  const again = settings(JSON.stringify(chosen.stored())).settings;
  assert.equal(again.values.scheme, "buttons");
  assert.equal(again.activePreset(), "original");
});

// Run with node --test Tests/tilt.test.cjs. No Unity or browser required.
const test = require("node:test");
const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const vm = require("node:vm");

const source = fs.readFileSync(path.join(__dirname, "../Assets/WebGLTemplates/Mobile/tilt.js"), "utf8");
const LEFT = 4, RIGHT = 8;

function phone(angle) {
  let now = 0;
  const screen = { orientation: { angle } };
  const window = { orientation: angle };
  const performance = { now: () => now };
  const tilt = vm.runInNewContext(source + "\nnew TiltBalance()", { screen, window, performance });
  return {
    tilt, screen, window,
    poll(beta, elapsed = 250) {
      tilt.update({ beta });
      now += elapsed;
      return tilt.read();
    }
  };
}

test("both landscape orientations map the low edge of the screen to its arrow key", () => {
  for (const angle of [90, -90, 270]) {
    const { poll } = phone(angle);
    const sign = angle === 90 ? 1 : -1;
    assert.equal(poll(0), 0);
    assert.equal(poll(-10 * sign), LEFT);
    assert.equal(poll(10 * sign), RIGHT);
    assert.equal(poll(0), 0);
  }
});

test("legacy iOS angle, calibration away from level, and flipping landscape", () => {
  const { tilt, screen, window, poll } = phone(-90);
  delete screen.orientation;
  assert.equal(poll(null), 0);
  assert.equal(poll(16), 0);
  assert.equal(poll(25), LEFT);
  tilt.calibrate();
  assert.equal(poll(25), 0);
  assert.equal(poll(16), RIGHT);
  window.orientation = 90;
  assert.equal(poll(-12), 0);
  assert.equal(poll(-20), LEFT);
  tilt.reset();
  assert.equal(tilt.read(), 0);
  assert.equal(poll(18), 0);
});

test("small movements and spikes stay neutral, sustained lean holds until release", () => {
  const { poll } = phone(90);
  assert.equal(poll(0), 0);
  assert.equal(poll(15, 8), 0);
  assert.equal(poll(4), 0);
  assert.equal(poll(9), RIGHT);
  assert.equal(poll(4), RIGHT);
  assert.equal(poll(2), 0);
  assert.equal(poll(-4), 0);
  assert.equal(poll(-9), LEFT);
  assert.equal(poll(-4), LEFT);
  assert.equal(poll(-2), 0);
});

test("a chosen balance point ignores the tap's nudge and outlives a reset and a new level", () => {
  const { tilt, poll } = phone(90);
  assert.equal(tilt.setLevel(), false);
  for (let i = 0; i < 20; i++) poll(20, 20);
  tilt.update({ beta: 32 });
  assert.equal(tilt.setLevel(), true);
  assert.ok(Math.abs(tilt.neutral - 20) < 0.01);
  assert.equal(poll(20), 0);
  assert.equal(poll(30), RIGHT);
  tilt.calibrate();
  assert.equal(poll(20), 0);
  tilt.reset();
  assert.equal(poll(10), LEFT);
  assert.equal(poll(20), 0);
});

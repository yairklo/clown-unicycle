// Screen-relative roll, in degrees. The virtual keys are the same left/right
// arrows that the tutorial, unfreeze check and stabilizer read on the keyboard.
class TiltBalance {
  constructor(options, now) {
    // Live object: the settings bar changes it while the game runs.
    this.options = options || {
      response: "switch", full: 18, dead: 5, curve: 1, strength: 100,
      smooth: 65, predict: 0, drift: "off", invert: false
    };
    this.now = now || (() => performance.now());
    this.chosen = null;  // the player's own balance point, in degrees
    this.reset();
  }

  // Forget the sensor, for example while the page is hidden. A balance point the
  // player chose survives until they choose another.
  reset() {
    this.angle = null;
    this.sample = null;
    this.history = [];
    this.calibrate();
  }

  // The player says "this is level". Use the moment before the tap, because the
  // tap itself nudges the phone.
  setLevel() {
    if (this.sample === null) return false;
    const now = this.now();
    const held = this.history.filter(([time]) => now - time <= 500);
    const steady = held.filter(([time]) => now - time >= 80);
    const used = steady.length ? steady : held;
    this.chosen = used.length
      ? used.reduce((sum, [, angle]) => sum + angle, 0) / used.length
      : this.sample;
    this.calibrate();
    return true;
  }

  calibrate() {
    this.neutral = this.sample === null ? null : this.chosen ?? this.sample;
    this.filtered = 0;
    this.rate = 0;
    this.value = 0;  // degrees from neutral after smoothing and look-ahead
    this.level = 0;  // signed share of the full balancing force, -1 to 1
    this.side = 0;
    this.carry = 0;
    this.lean = 0;
    this.edge = 0;   // key of a deliberate lean, used to restart after a fall
    this.lastRead = this.now();
  }

  update(event) {
    const { beta, gamma } = event;
    if (!Number.isFinite(beta)) return;

    // Phone sensors use the device's natural axes even when the screen flips.
    // At +90 the phone's bottom points right, at -90/270 it points left.
    const angle = ((screen.orientation?.angle ?? window.orientation ?? 90) + 360) % 360;
    const radians = Math.PI / 180;
    let down;
    if (angle === 90 || angle === 270) {
      down = Math.sin(beta * radians) * (angle === 90 ? 1 : -1);
    } else {
      // A device whose natural orientation is landscape uses the X axis.
      if (!Number.isFinite(gamma)) return;
      down = Math.cos(beta * radians) * Math.sin(gamma * radians) * (angle === 0 ? 1 : -1);
    }

    this.sample = Math.asin(down) / radians;
    if (angle !== this.angle) this.history = [];
    if (this.neutral === null || angle !== this.angle) this.calibrate();
    this.angle = angle;
    const now = this.now();
    this.history.push([now, this.sample]);
    while (now - this.history[0][0] > 500) this.history.shift();
  }

  // Smooth at the polling rate, even if the platform sends samples only on change.
  advance() {
    if (this.neutral === null) return;
    const o = this.options;
    const now = this.now();
    const dt = Math.max(0, now - this.lastRead);
    this.lastRead = now;
    if (dt) {
      const before = this.filtered;
      const weight = o.smooth > 0 ? 1 - Math.exp(-dt / o.smooth) : 1;
      this.filtered += weight * (this.sample - this.neutral - this.filtered);
      this.rate += (1 - Math.exp(-dt / 40)) * ((this.filtered - before) / dt - this.rate);
      // Optionally let neutral follow the way the player's grip slowly shifts.
      if (o.drift !== "off") {
        const step = this.filtered * (1 - Math.exp(-dt / (o.drift === "fast" ? 12000 : 40000)));
        this.neutral += step;
        this.filtered -= step;
      }
    }
    const value = (this.filtered + this.rate * o.predict) * (o.invert ? -1 : 1);
    this.value = value;

    let level;
    if (o.response === "gradual") {
      const reach = (Math.abs(value) - o.dead) / Math.max(1, o.full - o.dead);
      level = reach > 0 ? Math.sign(value) * Math.pow(Math.min(1, reach), o.curve) : 0;
    } else {
      // Engage at the edge of the dead zone and release at 60% of it, so the
      // key doesn't chatter.
      this.side = this.hold(this.side, value, o.dead);
      level = this.side;
    }
    this.level = level * o.strength / 100;

    this.lean = this.hold(this.lean, value, Math.max(5, o.dead));
    this.edge = this.lean < 0 ? 4 : this.lean > 0 ? 8 : 0;
  }

  hold(side, value, on) {
    if (value <= -on && value < 0) return -1;
    if (value >= on && value > 0) return 1;
    if ((side < 0 && value > -on * 0.6) || (side > 0 && value < on * 0.6)) return 0;
    return side;
  }

  // The game only knows "arrow held" or "not held". Partial force is made by
  // holding the arrow on a matching share of frames, spread evenly. The clown's
  // inertia averages them into a steady, weaker push.
  read() {
    if (this.neutral === null) return 0;
    this.advance();
    if (!this.level) {
      this.carry = 0;
      return 0;
    }
    if (this.carry * this.level < 0) this.carry = 0;
    this.carry += this.level;
    if (Math.abs(this.carry) < 0.999) return 0;
    this.carry -= Math.sign(this.level);
    return this.level < 0 ? 4 : 8;
  }
}

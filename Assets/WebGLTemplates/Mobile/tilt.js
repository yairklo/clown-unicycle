// Screen-relative roll, in degrees. The virtual keys are the same left/right
// arrows that the tutorial, unfreeze check and stabilizer read on the keyboard.
class TiltBalance {
  constructor() {
    this.reset();
  }

  reset() {
    this.angle = null;
    this.sample = null;
    this.calibrate();
  }

  calibrate() {
    this.neutral = this.sample;
    this.filtered = 0;
    this.key = 0;
    this.lastRead = performance.now();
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
    if (this.neutral === null || angle !== this.angle) this.calibrate();
    this.angle = angle;
  }

  // Smooth at the game's polling rate, even if the platform sends samples only
  // on change. Engage at 5 degrees and release at 3 to avoid chatter.
  read() {
    if (this.neutral === null) return 0;
    const now = performance.now();
    const weight = 1 - Math.exp(-(now - this.lastRead) / 65);
    this.lastRead = now;
    this.filtered += weight * (this.sample - this.neutral - this.filtered);

    if (this.filtered <= -5) this.key = 4;
    else if (this.filtered >= 5) this.key = 8;
    else if ((this.key === 4 && this.filtered > -3) ||
             (this.key === 8 && this.filtered < 3)) this.key = 0;
    return this.key;
  }
}

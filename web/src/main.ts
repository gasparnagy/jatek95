import { Machine } from "./dos/machine";
import { KB_CAPS, KB_NUM, KB_SCROLL } from "./dos/keyboard";
import { PROGRAMS, shell } from "./shell";
import { TouchKeys } from "./dos/touchkeys";
import "./style.css";

const canvas = document.getElementById("screen") as HTMLCanvasElement;
const m = new Machine(canvas);
m.keyboard.attach(window);

// Keyboard lights; Scroll Lock (= sound on/off in Bomba) can be clicked for keyboards without one.
const leds: [string, number][] = [["led-num", KB_NUM], ["led-caps", KB_CAPS], ["led-scroll", KB_SCROLL]];
m.keyboard.onFlags = () => {
  for (const [id, bit] of leds) document.getElementById(id)!.classList.toggle("on", (m.kbFlags & bit) !== 0);
};
document.getElementById("led-scroll")!.addEventListener("click", () => {
  m.speaker.unlock();
  m.keyboard.toggleScrollLock();
});
canvas.addEventListener("pointerdown", () => m.speaker.unlock());

const run = new URLSearchParams(location.search).get("run") ?? "bomba";
const autorun = PROGRAMS[run.split(" ")[0].toUpperCase()] ? [run] : [];
const touch = new TouchKeys(document.getElementById("touch")!, m.keyboard);
void shell(m, autorun, touch);

// Handle for debugging and automated checks from the browser console.
(window as unknown as { jatek95: Machine }).jatek95 = m;

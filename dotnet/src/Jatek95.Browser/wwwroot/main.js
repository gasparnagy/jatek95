// The thin JavaScript shim around the .NET program: canvas, audio, keys, storage.
// Everything about the virtual PC and the games is in C# (Jatek95.Dos, Jatek95.Games).

import { dotnet } from "./_framework/dotnet.js";
import { Speaker } from "./speaker.js?v=dev";
import { TouchKeys } from "./touch.js?v=dev";

const canvas = document.getElementById("screen");
const ctx = canvas.getContext("2d", { alpha: false });
let image = null; // the size follows the video mode
let pixels = null;
const speaker = new Speaker();
let touch = null;
let pendingTouch = null;

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

const leds = [["led-num", 0x20], ["led-caps", 0x40], ["led-scroll", 0x10]];

function storageGet(key) {
  try { return localStorage.getItem(key); } catch { return memory.get(key) ?? null; }
}
function storageSet(key, value) {
  try { localStorage.setItem(key, value); } catch { memory.set(key, value); }
}
function storageKeys() {
  try { return Object.keys(localStorage); } catch { return [...memory.keys()]; }
}
const memory = new Map(); // when localStorage is unavailable

// Language: Hungarian is the original, English is a translation. A ?lang= link wins,
// then the last choice on the switcher, then the browser's language.
const params = new URLSearchParams(location.search);
const LANG_KEY = "jatek95-lang";
const lang = ["hu", "en"].find((l) => l === params.get("lang"))
  ?? ["hu", "en"].find((l) => l === storageGet(LANG_KEY))
  ?? ((navigator.languages ?? [navigator.language]).some((l) => /^hu\b/i.test(l ?? "")) ? "hu" : "en");

const pageTexts = {
  hu: {
    loading: ".NET indul…",
    help: "Kattints a képernyőre, ha nem reagál · Hang: Scroll Lock (vagy kattints rá) · Parancsok: HELP",
    helpRepi: "Repülés: nyilak · Lövés: Shift (nyomva tartva) · Kilépés: Esc · Demó: írd be névnek, hogy Demo",
    helpRepi2: "Repülés: nyilak · Lövés: Shift (nyomva tartva) · Kilépés: Esc",
    helpLabirint: "Mozgás: nyilak · Gyorsítás: Shift + nyilak · Új játék: U · Demó: D · Segítség: F1 · Kilépés: Esc",
    helpTerlab: "Indulás: bármelyik billentyű · Előre: ↑ · Fordulás a nyílásokba: ← → · Hátraarc: ↓ · Térkép: F3 · Kilépés: Esc",
    helpTetris: "Mozgatás: ← → · Forgatás: ↑ · Le: ↓ · Ledobás: szóköz · Következő szint: Page Up · Szünet: P · Kilépés: Esc",
    helpKimittud: "Menü: nyilak, Enter · Mozgás: nyilak · Megfordulás: szóköz · 2. kukac: W A D Z, Ctrl · Szünet: P · Zene: M · Kilépés: Esc",
    helpTorpedo: "Egér vagy ujj: húzd a hajókat, kattints a lövéshez · Szóköz: véletlen elhelyezés · Nyilak, Enter: lövés · Új játék: F2 · Szabályok: F1",
    scrollTitle: "Kattints: hang be/ki (Scroll Lock)",
    keyboard: "Billentyűzet",
  },
  en: {
    loading: "Starting .NET…",
    help: "Click the screen if it does not respond · Sound: Scroll Lock (or click it) · Commands: HELP",
    helpRepi: "Fly: arrows · Fire: hold Shift · Quit: Esc · Demo: type Demo as your name",
    helpRepi2: "Fly: arrows · Fire: hold Shift · Quit: Esc",
    helpLabirint: "Move: arrows · Faster: Shift + arrows · New game: U · Demo: D · Help: F1 · Quit: Esc",
    helpTerlab: "Start: any key · Walk: ↑ · Turn into an opening: ← → · Turn back: ↓ · Map: F3 · Quit: Esc",
    helpTetris: "Move: ← → · Turn: ↑ · Down: ↓ · Drop: Space · Next level: Page Up · Pause: P · Quit: Esc",
    helpKimittud: "Menu: arrows, Enter · Move: arrows · Turn back: Space · 2nd worm: W A D Z, Ctrl · Pause: P · Music: M · Quit: Esc",
    helpTorpedo: "Mouse or finger: drag the ships, click to shoot · Space: random placement · Arrows, Enter: shoot · New game: F2 · Rules: F1",
    scrollTitle: "Click: sound on/off (Scroll Lock)",
    keyboard: "Keyboard",
  },
}[lang];
document.documentElement.lang = lang;
document.querySelectorAll("[data-text]").forEach((e) => { e.textContent = pageTexts[e.dataset.text]; });
document.querySelectorAll("[data-title]").forEach((e) => { e.title = pageTexts[e.dataset.title]; });

// The switcher restarts the whole thing in the other language, straight into the game.
for (const a of document.querySelectorAll("#lang a")) {
  a.classList.toggle("current", a.dataset.lang === lang);
  if (a.dataset.lang === lang) a.setAttribute("aria-current", "true");
  const url = new URL(location.href);
  url.searchParams.set("lang", a.dataset.lang);
  url.searchParams.set("play", "");
  a.href = url.search;
  a.addEventListener("click", () => storageSet(LANG_KEY, a.dataset.lang));
}

// The page opens on the game's story (English only, whatever the game's language) and the
// game starts with the Play button; ?play skips the story. .NET loads while the story is read.
// (The page shows the game on the click by itself, in case this module comes late.)
const playing = new Promise((resolve) => {
  if (params.has("play") || document.body.classList.contains("playing")) return resolve();
  document.getElementById("play").addEventListener("click", () => {
    speaker.unlock(); // the click lets the page make sound
    resolve();
  }, { once: true });
});
playing.then(() => {
  document.body.classList.replace("reading", "playing");
  window.scrollTo(0, 0);
});

const run = params.get("run") ?? document.body.dataset.run ?? "bomba";
const runtime = await dotnet.withApplicationArguments(run, lang).create();

runtime.setModuleImports("main.js", {
  now: () => performance.now(),
  sleep,
  // Yield to the browser's event loop (lets it paint and deliver keys).
  yieldToBrowser: () => new Promise((resolve) => {
    const ch = new MessageChannel();
    ch.port1.onmessage = () => resolve();
    ch.port2.postMessage(null);
  }),
  present: (view, width, height) => {
    if (image?.width !== width || image.height !== height) {
      canvas.width = width;
      canvas.height = height;
      image = ctx.createImageData(width, height);
      pixels = new Uint8Array(image.data.buffer);
      // The window of a Windows program is taller than it is wide; everything else is a 4:3 monitor.
      document.body.classList.toggle("window", height > width);
    }
    view.copyTo(pixels);
    ctx.putImageData(image, 0, 0);
  },
  speaker: {
    on: (hz, vt) => speaker.on(hz, vt),
    off: (vt) => speaker.off(vt),
    tone: (hz, ms, vt) => speaker.tone(hz, ms, vt),
    samples: (view, hz, direct) => speaker.samples(view.slice(), hz, direct),
  },
  setLeds: (flags) => {
    for (const [id, bit] of leds) document.getElementById(id).classList.toggle("on", (flags & bit) !== 0);
    touch?.setFlags(flags);
  },
  storage: { get: storageGet, set: storageSet, keys: storageKeys },
  touch: {
    show: (json) => {
      if (touch) touch.show(JSON.parse(json));
      else pendingTouch = json;
    },
  },
});

const exports = await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName);
const net = exports.Jatek95.Browser.Interop;
document.getElementById("loading").remove();
await playing;

// Keys go to the BIOS keyboard in .NET; it says whether the browser should leave them alone.
window.addEventListener("keydown", (e) => {
  speaker.unlock();
  if (net.KeyDown(e.key, e.code, e.shiftKey, e.ctrlKey, e.altKey, e.metaKey, e.repeat)) e.preventDefault();
});
window.addEventListener("keyup", (e) => net.KeyUp(e.code, e.shiftKey, e.ctrlKey, e.altKey));
window.addEventListener("blur", () => net.Blur());
canvas.addEventListener("pointerdown", () => speaker.unlock());

// The mouse, for the Windows program. A finger is a mouse with its button down.
const [MOVE, DOWN, UP] = [0, 1, 2];
const AWAY = -1000; // the pointer is not over the screen
const mouse = (action, e) => {
  const r = canvas.getBoundingClientRect();
  net.Mouse(action,
    Math.floor((e.clientX - r.left) * canvas.width / r.width),
    Math.floor((e.clientY - r.top) * canvas.height / r.height), e.button === 2);
};
canvas.addEventListener("pointermove", (e) => { if (e.isPrimary) mouse(MOVE, e); });
canvas.addEventListener("pointerdown", (e) => {
  if (!e.isPrimary || (e.button !== 0 && e.button !== 2) || !net.UsesMouse()) return;
  canvas.setPointerCapture(e.pointerId);
  mouse(DOWN, e);
});
// While a button is held, the browser reports the other one as a move.
canvas.addEventListener("mousedown", (e) => { if (e.button === 2 && e.buttons & 1) mouse(DOWN, e); });
canvas.addEventListener("pointerup", (e) => {
  if (!e.isPrimary) return;
  mouse(UP, e);
  if (e.pointerType !== "mouse") net.Mouse(MOVE, AWAY, AWAY, false);
});
canvas.addEventListener("pointercancel", () => net.Mouse(UP, AWAY, AWAY, false));
canvas.addEventListener("pointerleave", () => net.Mouse(MOVE, AWAY, AWAY, false));
canvas.addEventListener("contextmenu", (e) => { if (net.UsesMouse()) e.preventDefault(); });

// Scroll Lock (= sound on/off in Bomba) can be clicked for keyboards without one.
document.getElementById("led-scroll").addEventListener("click", () => {
  speaker.unlock();
  net.ToggleScrollLock();
});

touch = new TouchKeys(document.getElementById("touch"), net, () => speaker.unlock(), pageTexts.keyboard);
if (pendingTouch) touch.show(JSON.parse(pendingTouch));

const frame = (now) => {
  net.Frame(now);
  requestAnimationFrame(frame);
};
requestAnimationFrame(frame);

canvas.focus();

// Handle for debugging and automated checks from the browser console.
window.jatek95 = net;

runtime.runMain().catch((e) => console.error(e));

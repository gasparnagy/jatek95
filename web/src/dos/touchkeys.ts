// On-screen keys for phones and tablets: a row of big buttons for the keys the
// running program needs, plus a button that opens the device's own keyboard
// for typing (names in the high-score list, commands at the prompt).

import { KB_SCROLL, SPECIAL, type Key, type Keyboard } from "./keyboard";
import { toByte } from "./cp852";

/** One on-screen key. `key` is a key name as in KeyboardEvent.key ("Enter", " ", "ArrowUp", "p"...). */
export interface TouchKey {
  key: string;
  label: string;
  /** Wider button (e.g. Space). */
  wide?: boolean;
}

const EXT_SCAN: Record<string, number> = {
  ArrowUp: 0x48, ArrowDown: 0x50, ArrowLeft: 0x4b, ArrowRight: 0x4d, F1: 0x3b, F3: 0x3d,
};

function toBiosKey(name: string): Key | null {
  if (SPECIAL[name]) return SPECIAL[name];
  if (EXT_SCAN[name] !== undefined) return { ascii: 0, scan: EXT_SCAN[name] };
  if (name.length === 1) return { ascii: toByte(name), scan: 0 };
  return null;
}

export class TouchKeys {
  private row: HTMLElement;
  private input: HTMLInputElement;

  constructor(private host: HTMLElement, private kb: Keyboard) {
    this.row = document.createElement("div");
    this.row.className = "keys";
    host.append(this.row);

    // Hidden text field that brings up the phone's keyboard; what is typed goes to the BIOS buffer.
    const input = document.createElement("input");
    input.className = "type-sink";
    input.setAttribute("autocapitalize", "off");
    input.setAttribute("autocomplete", "off");
    input.setAttribute("autocorrect", "off");
    input.spellcheck = false;
    input.addEventListener("beforeinput", (e) => {
      if (e.inputType === "deleteContentBackward") {
        this.tap(SPECIAL.Backspace);
        e.preventDefault();
      } else if (e.inputType === "insertLineBreak") {
        this.tap(SPECIAL.Enter);
        e.preventDefault();
      }
    });
    input.addEventListener("input", () => {
      if (input.value) kb.typeText(input.value);
      input.value = "";
    });
    host.append(input);
    this.input = input;
    kb.onFlags = chain(kb.onFlags, () => this.refreshLocks());
  }

  /** Show the keys a program needs. Called whenever a program starts or ends. */
  set(keys: TouchKey[], options: { typing?: boolean; scrollLock?: string } = {}): void {
    this.row.replaceChildren();
    const wide: HTMLButtonElement[] = [];
    for (const k of keys) {
      const bios = toBiosKey(k.key);
      if (!bios) continue;
      const b = this.button(k.label, k.wide, (down) => {
        if (down) this.kb.press(bios, "touch:" + k.key);
        else this.kb.release("touch:" + k.key);
      });
      if (k.wide) wide.push(b);
      else this.row.append(b);
    }
    if (options.scrollLock) {
      const b = this.button(options.scrollLock, false, (down) => {
        if (down) { this.kb.onActivity(); this.kb.toggleScrollLock(); }
      });
      b.classList.add("lock");
      this.row.append(b);
    }
    if (options.typing) {
      this.row.append(this.button("⌨", false, (down) => {
        if (down) this.input.focus();
      }, "Billentyűzet"));
    }
    this.row.append(...wide); // the big key goes on its own row at the bottom, under the thumb
    this.refreshLocks();
  }

  private tap(key: Key): void {
    this.kb.press(key, "touch:tap");
    this.kb.release("touch:tap");
  }

  private button(label: string, wide: boolean | undefined, act: (down: boolean) => void, title?: string): HTMLButtonElement {
    const b = document.createElement("button");
    b.type = "button";
    b.textContent = label;
    if (title) b.title = title;
    if (wide) b.classList.add("wide");
    b.addEventListener("pointerdown", (e) => {
      e.preventDefault(); // keep focus where it is, no double-tap zoom
      b.setPointerCapture(e.pointerId);
      b.classList.add("down");
      act(true);
    });
    const up = () => {
      if (!b.classList.contains("down")) return;
      b.classList.remove("down");
      act(false);
    };
    b.addEventListener("pointerup", up);
    b.addEventListener("pointercancel", up);
    b.addEventListener("contextmenu", (e) => e.preventDefault());
    return b;
  }

  private refreshLocks(): void {
    const on = (this.kb.flags & KB_SCROLL) !== 0;
    this.row.querySelectorAll(".lock").forEach((b) => b.classList.toggle("on", on));
  }

  get element(): HTMLElement {
    return this.host;
  }
}

function chain(a: () => void, b: () => void): () => void {
  return () => { a(); b(); };
}

// On-screen keys for phones and tablets: a row of big buttons for the keys the
// running program needs, plus a button that opens the device's own keyboard
// for typing (names in the high-score list, commands at the prompt).
// Which keys to show comes from .NET (Shell.Programs); presses go back to the
// BIOS keyboard in .NET.

const SCROLL_LOCK = 0x10;

export class TouchKeys {
  flags = 0;

  constructor(host, net, onActivity, keyboardTitle = "Billentyűzet") {
    this.keyboardTitle = keyboardTitle;
    this.net = net;
    this.onActivity = onActivity;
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
        this.tap("Backspace");
        e.preventDefault();
      } else if (e.inputType === "insertLineBreak") {
        this.tap("Enter");
        e.preventDefault();
      }
    });
    input.addEventListener("input", () => {
      if (input.value) net.TypeText(input.value);
      input.value = "";
    });
    host.append(input);
    this.input = input;
  }

  /** Show the keys a program needs: { keys: [{key, label, wide, row}], typing, scrollLock }. */
  show(spec) {
    this.row.replaceChildren();
    const wide = [];
    const lower = []; // keys of the second row (arrows)
    for (const k of spec.keys) {
      const id = "touch:" + k.key;
      const b = this.button(k.label, k.wide, (down) => {
        if (down) this.net.TouchDown(k.key, id);
        else this.net.TouchUp(k.key, id);
      });
      if (k.wide) wide.push(b);
      else if (k.row) lower.push(b);
      else this.row.append(b);
    }
    if (spec.scrollLock) {
      const b = this.button(spec.scrollLock, false, (down) => {
        if (down) this.net.ToggleScrollLock();
      });
      b.classList.add("lock");
      this.row.append(b);
    }
    if (spec.typing) {
      this.row.append(this.button("⌨", false, (down) => {
        if (down) this.input.focus();
      }, this.keyboardTitle));
    }
    if (lower.length) {
      const br = document.createElement("div");
      br.className = "break";
      this.row.append(br, ...lower);
    }
    this.row.append(...wide); // the big key goes on its own row at the bottom, under the thumb
    this.setFlags(this.flags);
  }

  setFlags(flags) {
    this.flags = flags;
    const on = (flags & SCROLL_LOCK) !== 0;
    this.row.querySelectorAll(".lock").forEach((b) => b.classList.toggle("on", on));
  }

  tap(key) {
    this.net.TouchDown(key, "touch:tap");
    this.net.TouchUp(key, "touch:tap");
  }

  button(label, wide, act, title) {
    const b = document.createElement("button");
    b.type = "button";
    b.textContent = label;
    if (title) b.title = title;
    if (wide) b.classList.add("wide");
    b.addEventListener("pointerdown", (e) => {
      e.preventDefault(); // keep focus where it is, no double-tap zoom
      b.setPointerCapture(e.pointerId);
      b.classList.add("down");
      this.onActivity();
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
}

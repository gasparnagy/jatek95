// A tiny "C:" drive kept in the browser's localStorage, so high-score files survive.

const PREFIX = "jatek95:C:\\JATEK\\";

function b64(bytes: Uint8Array): string {
  let s = "";
  bytes.forEach((b) => (s += String.fromCharCode(b)));
  return btoa(s);
}

function unb64(s: string): Uint8Array {
  const bin = atob(s);
  return Uint8Array.from(bin, (c) => c.charCodeAt(0));
}

export class Disk {
  private mem = new Map<string, Uint8Array>(); // used when localStorage is unavailable

  private key(name: string): string {
    return PREFIX + name.toUpperCase();
  }

  exists(name: string): boolean {
    return this.load(name) !== null;
  }

  load(name: string): Uint8Array | null {
    try {
      const v = localStorage.getItem(this.key(name));
      return v === null ? null : unb64(v);
    } catch {
      return this.mem.get(this.key(name)) ?? null;
    }
  }

  save(name: string, data: Uint8Array): void {
    try {
      localStorage.setItem(this.key(name), b64(data));
    } catch {
      this.mem.set(this.key(name), data.slice());
    }
  }

  /** Names of the files on the disk. */
  list(): string[] {
    const out: string[] = [];
    try {
      for (let i = 0; i < localStorage.length; i++) {
        const k = localStorage.key(i)!;
        if (k.startsWith(PREFIX)) out.push(k.slice(PREFIX.length));
      }
    } catch {
      for (const k of this.mem.keys()) out.push(k.slice(PREFIX.length));
    }
    return out.sort();
  }
}

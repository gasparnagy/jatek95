// Pascal typed files ("file of T") with {$I-} error reporting through IOResult.

import type { Machine } from "./machine";

export interface RecordCodec<T> {
  size: number;
  encode(value: T, out: Uint8Array): void;
  decode(bytes: Uint8Array): T;
}

export class TypedFile<T> {
  private name = "";
  private data: Uint8Array = new Uint8Array(0);
  private pos = 0; // in records
  private isOpen = false;

  constructor(private m: Machine, private codec: RecordCodec<T>) {}

  assign(name: string): void {
    this.name = name;
  }

  reset(): void {
    const d = this.m.disk.load(this.name);
    if (!d) return this.m.setIoError(2); // file not found
    this.data = d;
    this.pos = 0;
    this.isOpen = true;
  }

  rewrite(): void {
    this.data = new Uint8Array(0);
    this.pos = 0;
    this.isOpen = true;
    this.flush();
  }

  read(): T {
    const n = this.codec.size;
    if (!this.isOpen) { this.m.setIoError(103); return this.codec.decode(new Uint8Array(n)); }
    if ((this.pos + 1) * n > this.data.length) { this.m.setIoError(100); return this.codec.decode(new Uint8Array(n)); }
    const v = this.codec.decode(this.data.slice(this.pos * n, (this.pos + 1) * n));
    this.pos++;
    return v;
  }

  write(v: T): void {
    if (!this.isOpen) return this.m.setIoError(103);
    const n = this.codec.size;
    const end = (this.pos + 1) * n;
    if (end > this.data.length) {
      const bigger = new Uint8Array(end);
      bigger.set(this.data);
      this.data = bigger;
    }
    const rec = new Uint8Array(n);
    this.codec.encode(v, rec);
    this.data.set(rec, this.pos * n);
    this.pos++;
    this.flush();
  }

  seek(n: number): void {
    if (!this.isOpen) return this.m.setIoError(103);
    this.pos = n;
  }

  fileSize(): number {
    return Math.floor(this.data.length / this.codec.size);
  }

  filePos(): number {
    return this.pos;
  }

  eof(): boolean {
    return this.pos >= this.fileSize();
  }

  truncate(): void {
    if (!this.isOpen) return this.m.setIoError(103);
    this.data = this.data.slice(0, this.pos * this.codec.size);
    this.flush();
  }

  close(): void {
    if (this.isOpen) this.flush();
    this.isOpen = false;
  }

  private flush(): void {
    this.m.disk.save(this.name, this.data);
  }
}

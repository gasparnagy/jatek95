// The high-score record shared by BOMBA and CSUCSNEZ:
//   ad = record nev: string[8]; pont: integer; end;   (11 bytes in CSUCSTAR.TOK)

import { chr, toByte } from "../../dos/cp852";
import type { RecordCodec } from "../../dos/files";
import { int16 } from "../../dos/pascal";

export interface Ad {
  nev: string;
  pont: number;
}

export const adCodec: RecordCodec<Ad> = {
  size: 11,
  encode(v, out) {
    const nev = v.nev.slice(0, 8);
    out[0] = nev.length;
    for (let i = 0; i < nev.length; i++) out[1 + i] = toByte(nev[i]);
    const p = int16(v.pont) & 0xffff;
    out[9] = p & 0xff;
    out[10] = p >> 8;
  },
  decode(b) {
    let nev = "";
    for (let i = 0; i < Math.min(b[0], 8); i++) nev += chr(b[1 + i]);
    return { nev, pont: int16(b[9] | (b[10] << 8)) };
  },
};

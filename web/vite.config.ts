import { defineConfig } from "vite";
import { viteSingleFile } from "vite-plugin-singlefile";

// `npm run build` makes a normal static site (for GitHub Pages);
// `npm run build:single` makes one self-contained HTML file.
export default defineConfig(({ mode }) => ({
  base: "./",
  plugins: mode === "single" ? [viteSingleFile()] : [],
  build: { outDir: mode === "single" ? "dist-single" : "dist" },
}));

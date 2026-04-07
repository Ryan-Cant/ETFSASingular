import { defineConfig } from "vite";
import react from "@vitejs/plugin-react-swc";

export default defineConfig(({ mode }) => ({
  plugins: [
    react({
      tsDecorators: true,
    }),
  ],
  server: {
    port: 3000,
    open: false,
  },
  base: mode === "uat" ? "/EtfSA_UAT" : "/",
  build: {
    outDir: "build",
    rollupOptions: {
      output: {
        manualChunks(id: string) {
          if (id.includes("@singularsystems")) {
            return "singular-neo";
          }
        },
      },
    },
  },
  css: {
    preprocessorOptions: {
      scss: {
        api: "modern-compiler",
        quietDeps: true,
        silenceDeprecations: ["import"],
      },
    },
  },
}));

import { defineConfig } from "vite";
import react from "@vitejs/plugin-react-swc";

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      "/Weather": {
        target: "https://localhost:7139", // your .NET API URL
        changeOrigin: true,
        secure: false,
      },
    },
  },
});

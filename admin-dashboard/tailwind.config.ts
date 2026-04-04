import type { Config } from "tailwindcss";

const config: Config = {
  content: [
    "./pages/**/*.{js,ts,jsx,tsx}",
    "./components/**/*.{js,ts,jsx,tsx}",
    "./hooks/**/*.{js,ts,jsx,tsx}"
  ],
  theme: {
    extend: {
      colors: {
        ink: {
          50: "#f8fafc",
          100: "#eef2f7",
          200: "#d7e0eb",
          700: "#364152",
          800: "#1f2937",
          900: "#111827"
        },
        accent: {
          50: "#ecfeff",
          100: "#cffafe",
          500: "#06b6d4",
          600: "#0891b2",
          700: "#0f766e"
        },
        success: "#15803d",
        danger: "#b91c1c",
        warning: "#b45309"
      },
      boxShadow: {
        panel: "0 12px 30px -18px rgba(15, 23, 42, 0.35)"
      },
      backgroundImage: {
        "dashboard-glow":
          "radial-gradient(circle at top left, rgba(6, 182, 212, 0.16), transparent 30%), radial-gradient(circle at top right, rgba(15, 118, 110, 0.14), transparent 28%)"
      }
    }
  },
  plugins: []
};

export default config;

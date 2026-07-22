/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./Pages/**/*.cshtml",
    "./Areas/**/*.cshtml",
    "./wwwroot/**/*.html",
    "./wwwroot/js/**/*.js"
  ],
  darkMode: false,
  theme: {
    extend: {
      colors: {
        bg: "#0a0a0a",
        surface: "#141414",
        surface2: "#1c1c1c",
        line: "#2a2a2a",
        ink: "#f5f5f5",
        muted: "#a3a3a3",
        gold: {
          DEFAULT: "#c6a75e",
          light: "#ddc389",
          dark: "#9c8047"
        }
      },
      fontFamily: {
        display: ["Cormorant Garamond", "serif"],
        body: ["DM Sans", "sans-serif"]
      },
      letterSpacing: {
        widest2: "0.28em"
      },
      boxShadow: {
        gold: "0 8px 30px -10px rgba(198, 167, 94, 0.35)",
        card: "0 10px 40px -12px rgba(0, 0, 0, 0.6)"
      },
      borderRadius: {
        xl2: "1.25rem"
      },
      transitionTimingFunction: {
        premium: "cubic-bezier(0.16, 1, 0.3, 1)"
      }
    }
  },
  plugins: []
};

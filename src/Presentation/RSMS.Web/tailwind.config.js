/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
  ],
  theme: {
    extend: {
      colors: {
        primary: '#1E3A5F',
        accent: '#00A896',
        warn: '#E63946',
        success: '#2DC653',
        warning: '#F4A261',
        info: '#457B9D',
      },
    },
  },
  plugins: [],
}

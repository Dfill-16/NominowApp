/** @type {import('tailwindcss').Config} */
module.exports = {
    content: [
        './Views/**/*.cshtml',      // Todas tus vistas Razor
        './wwwroot/**/*.html',      // Si tienes HTML fuera de Razor
        './wwwroot/js/**/*.js'      // Si usas clases dinámicas desde JS
    ],
    theme: {
        extend: {},
    },
    plugins: [],
}

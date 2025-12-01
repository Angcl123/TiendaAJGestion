// Espera a que todo el contenido de la página se cargue
document.addEventListener('DOMContentLoaded', (event) => {

    const themeToggle = document.getElementById('theme-toggle');
    const htmlEl = document.documentElement; // La etiqueta <html>

    // 1. Función para establecer el estado inicial del interruptor
    function setInitialToggleState() {
        // Obtenemos el tema actual (que ya fue aplicado por el script en el <head>)
        var currentTheme = htmlEl.getAttribute('data-bs-theme');

        if (currentTheme === 'dark') {
            themeToggle.checked = true;
        } else {
            themeToggle.checked = false;
        }
    }

    setInitialToggleState(); // Ejecutamos la función al cargar

    // 2. Añadir el listener para cuando el usuario hace clic en el interruptor
    themeToggle.addEventListener('change', function () {
        if (this.checked) {
            // Si está marcado, es modo oscuro
            htmlEl.setAttribute('data-bs-theme', 'dark');
            localStorage.setItem('theme', 'dark');
        } else {
            // Si no, es modo claro
            htmlEl.setAttribute('data-bs-theme', 'light');
            localStorage.setItem('theme', 'light');
        }
    });

    // Inicializar Toasts de Bootstrap automáticamente
    var toastElList = [].slice.call(document.querySelectorAll('.toast'));
    var toastList = toastElList.map(function (toastEl) {
        // Crear la instancia de Bootstrap Toast
        return new bootstrap.Toast(toastEl, { delay: 5000 });
    });

    // Mostrar los toasts que ya existen en la página (los del TempData)
    toastList.forEach(toast => toast.show());


    // Protección contra Doble Clic para todos los formularios
    document.addEventListener('submit', function (e) {
        var form = e.target;

        // Si el formulario es válido
        if (form.checkValidity()) {
            // Buscar el botón de submit dentro de este formulario
            var btn = form.querySelector('button[type="submit"]');

            if (btn) {
                // Deshabilitar el botón para evitar más clics
                // Usamos un pequeño timeout para no bloquear el envío actual
                setTimeout(function () {
                    btn.disabled = true;
                    // Guarda el texto original y cambiarlo a "Guardando..."
                    var originalText = btn.innerText;
                    btn.innerHTML = '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Guardando...';
                }, 10);
            }
        }
    });
});
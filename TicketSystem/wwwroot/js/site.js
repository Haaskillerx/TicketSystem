// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.



function formatDate(dateString) {

    const date = new Date(dateString);

    const months = [
        "Jan", "Feb", "Mar", "Apr", "May", "Jun",
        "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
    ];

    const day = String(date.getDate()).padStart(2, "0");
    const month = months[date.getMonth()];
    const year = date.getFullYear();

    const hours = String(date.getHours()).padStart(2, "0");
    const minutes = String(date.getMinutes()).padStart(2, "0");

    return `${day} ${month} ${year} ${hours}:${minutes}`;
}


/* Funcion para POPOVER de BootStrap */
/* Funcion para POPOVER de BootStrap */
/* Funcion para POPOVER de BootStrap */
document.addEventListener("DOMContentLoaded", function () {

    const popoverTriggerList = document.querySelectorAll('[data-bs-toggle="popover"]');

    popoverTriggerList.forEach(el => {
        new bootstrap.Popover(el, {
            html: true,
            container: 'body'
        });
    });

    document.addEventListener("click", function (e) {

        popoverTriggerList.forEach(el => {

            const popover = bootstrap.Popover.getInstance(el);

            if (!popover) return;

            const tip = popover.tip;

            // Si el click fue sobre el botón o sobre el popover, no hacer nada
            if (el.contains(e.target) || (tip && tip.contains(e.target))) {
                return;
            }

            popover.hide();

        });

    });

});
/* Funcion para POPOVER de BootStrap */
/* Funcion para POPOVER de BootStrap */
/* Funcion para POPOVER de BootStrap */
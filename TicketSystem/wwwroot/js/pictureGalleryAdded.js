

const maxImages = 12;
const previewContainer = document.getElementById("previewContainer");
const extraImagesInput = document.getElementById("extraImagesInput");
const extraImagesCount = document.getElementById("extraImagesCount");

let selectedFiles = []; // Guarda objetos File

document.getElementById("btnSelectImages").addEventListener("click", () => {
    extraImagesInput.click();
});

extraImagesInput.addEventListener("change", function (event) {
    const files = Array.from(event.target.files);

    if (selectedFiles.length + files.length > maxImages) {
        alert("Solo puedes subir un máximo de 12 imágenes.");
        return;
    }

    files.forEach(file => {
        selectedFiles.push(file);
        displayThumbnail(file);
    });

    extraImagesCount.value = selectedFiles.length;
});


function displayThumbnail(file) {
    const reader = new FileReader();
    reader.onload = function (e) {
        const div = document.createElement("div");
        div.classList.add("thumb");

        div.innerHTML = `
                <img src="${e.target.result}" />
                <button class="remove">&times;</button>
            `;

        div.querySelector(".remove").addEventListener("click", function () {
            div.remove();
            removeImage(file);
        });

        previewContainer.appendChild(div);
    };

    reader.readAsDataURL(file);
}

function removeImage(file) {
    selectedFiles = selectedFiles.filter(f => f !== file);
    extraImagesCount.value = selectedFiles.length;
}

// Enviar los archivos al controlador
document.querySelector("form").addEventListener("submit", function (e) {
    const formData = new FormData(this);

    selectedFiles.forEach(file => {
        formData.append("extraImages", file);
    });

    // Sobrescribimos el envío normal
    e.preventDefault();

    fetch(this.action, {
        method: this.method,
        body: formData
    }).then(res => {
        if (res.ok) {
            window.location.reload();
        }
    });
});









/********** Delete MainPicture from Database */
/********** Delete MainPicture from Database */
/********** Delete MainPicture from Database */

document.getElementById("btnDeleteMainPic")?.addEventListener("click", function () {

    const id = this.dataset.id;

    Swal.fire({
        title: "Delete Main Picture?",
        text: "This action cannot be undone.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#d33",
        cancelButtonColor: "#3085d6",
        confirmButtonText: "Yes, delete",
        cancelButtonText: "Cancel"
    }).then((result) => {

        if (!result.isConfirmed) return;

        let formData = new FormData();
        formData.append("id", id);
        formData.append("__RequestVerificationToken",
            document.querySelector("input[name='__RequestVerificationToken']").value
        );

        fetch("/Admin/Inversiones/deleteMainPicture", {
            method: "POST",
            body: formData
        })
            .then(r => r.json())
            .then(data => {

                if (data.success) {

                    // Ocultar UI
                    document.getElementById("mainPicImg").style.display = "none";
                    document.getElementById("btnDeleteMainPic").style.display = "none";

                    Swal.fire({
                        icon: "success",
                        title: "Deleted!",
                        text: data.message
                    });
                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        text: data.message
                    });
                }

            })
            .catch(err => {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    text: "Unexpected error: " + err
                });
            });
    });
});


/********** Delete MainPicture from Database */
/********** Delete MainPicture from Database */
/********** Delete MainPicture from Database */
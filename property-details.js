// ------------------------------
// PROPERTY GALLERY
// ------------------------------

const mainImage = document.getElementById("mainImage");

const thumbnails = document.querySelectorAll(".thumb");

let current = 0;

function showImage(index) {

    if (thumbnails.length === 0) return;

    if (index < 0)
        index = thumbnails.length - 1;

    if (index >= thumbnails.length)
        index = 0;

    current = index;

    mainImage.src = thumbnails[current].src;
    document.getElementById("currentImage").textContent = current + 1;
    thumbnails.forEach(t => t.classList.remove("active"));

    thumbnails[current].classList.add("active");
}

function nextImage() {
    showImage(current + 1);
}

function previousImage() {
    showImage(current - 1);
}

function changeImage(index) {
    showImage(index);
}
thumbnails.forEach((thumb, index) => {

    thumb.addEventListener("click", function () {

        showImage(index);

    });

});

// Keyboard arrows

document.addEventListener("keydown", function (e) {

    if (e.key === "ArrowRight")
        nextImage();

    if (e.key === "ArrowLeft")
        previousImage();

});

// Auto slide every 5 seconds

if (thumbnails.length > 1) {

    setInterval(function () {

        nextImage();

    }, 5000);

}

function printProperty() {
    window.print();
}

// Initialize

showImage(0);
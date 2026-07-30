window.addEventListener("scroll", () => {

    const navbar = document.querySelector(".custom-navbar");

    if (window.scrollY > 20) {

        navbar.style.boxShadow = "0 12px 35px rgba(0,0,0,.08)";
        navbar.style.background = "rgba(255,255,255,.95)";

    }
    else {

        navbar.style.boxShadow = "none";
        navbar.style.background = "#fff";

    }

});

function setSlide(img) {

    document.getElementById("mainImage").src = img.src;

    document.querySelectorAll(".thumb")
        .forEach(t => t.classList.remove("active"));

    img.classList.add("active");

}

function changeSlide(direction) {

    let thumbs = document.querySelectorAll(".thumb");

    let active = document.querySelector(".thumb.active");

    let index = [...thumbs].indexOf(active);

    index += direction;

    if (index < 0)
        index = thumbs.length - 1;

    if (index >= thumbs.length)
        index = 0;

    thumbs[index].click();

}
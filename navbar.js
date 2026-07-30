document.addEventListener("DOMContentLoaded", () => {

    console.log("Navbar Loaded");

    const dropdown = document.querySelector(".user-dropdown");
    const button = document.querySelector(".user-toggle");

    console.log(dropdown);
    console.log(button);

    if (dropdown && button) {

        button.addEventListener("click", function (e) {

            e.preventDefault();
            e.stopPropagation();

            console.log("Button clicked");

            dropdown.classList.toggle("active");

            console.log(dropdown.classList);

        });

        document.addEventListener("click", function () {

            dropdown.classList.remove("active");

        });

    }

});
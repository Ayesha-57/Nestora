document.addEventListener("DOMContentLoaded", function () {

    const shareButtons = document.querySelectorAll(".sharePropertyBtn");

    shareButtons.forEach(btn => {

        btn.addEventListener("click", async function () {

            const shareData = {
                title: document.title,
                text: "Check out this property on Nestora!",
                url: window.location.href
            };

            if (navigator.share) {

                try {

                    await navigator.share(shareData);

                }
                catch {

                    console.log("Share cancelled.");

                }

            }
            else {

                await navigator.clipboard.writeText(window.location.href);

                alert("Property link copied to clipboard!");

            }

        });

    });

});
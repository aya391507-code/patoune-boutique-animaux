document.addEventListener("DOMContentLoaded", function () {
    var sidebar = document.getElementById("sidebar");
    var mainContent = document.getElementById("mainContent");
    var toggleButton = document.getElementById("toggleMenu");

    if (!sidebar || !mainContent || !toggleButton) {
        return;
    }

    toggleButton.addEventListener("click", function () {
        if (sidebar.style.display === "none") {
            sidebar.style.display = "block";
            mainContent.classList.remove("col-md-12");
            mainContent.classList.add("col-md-10");
        } else {
            sidebar.style.display = "none";
            mainContent.classList.remove("col-md-10");
            mainContent.classList.add("col-md-12");
        }
    });
});
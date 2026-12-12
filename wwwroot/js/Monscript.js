$(document).on("click", ".PlusProducts", function (event) {
    event.preventDefault();
    var id = $(this).attr("data-id");
    if (id) {
        $.post("/Panier/PlusProduct", { id: id }, function () {
            window.location.href = "/Panier";
        });
    }
});

$(document).on("click", ".MinProducts", function (event) {
    event.preventDefault();
    var id = $(this).attr("data-id");
    if (id) {
        $.post("/Panier/MinusProduct", { id: id }, function () {
            window.location.href = "/Panier";
        });
    }
});

$(document).on("click", ".RemoveLink", function (event) {
    event.preventDefault();
    var id = $(this).attr("data-id");
    if (id) {
        $.post("/Panier/RemoveProduct", { id: id }, function () {
            window.location.href = "/Panier";
        });
    }
});
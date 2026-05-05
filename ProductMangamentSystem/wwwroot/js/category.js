document.addEventListener("DOMContentLoaded", function () {

    document.querySelectorAll(".edit-btn").forEach(button => {
        button.addEventListener("click", function () {

            var id = this.getAttribute("data-id");
            var name = this.getAttribute("data-name");
            var isActive = this.getAttribute("data-active") === "True";

            document.getElementById("CategoryId").value = id;
            document.getElementById("CategoryName").value = name;
            document.getElementById("IsActiveCheckbox").checked = isActive;

            document.querySelector(".btn").value = "Update";
        });
    });

});
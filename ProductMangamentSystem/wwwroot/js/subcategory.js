document.addEventListener("DOMContentLoaded", function () {

    document.querySelectorAll(".edit-btn").forEach(btn => {

        btn.addEventListener("click", function () {

            let id = this.getAttribute("data-id");
            let name = this.getAttribute("data-name");
            let isActive = this.getAttribute("data-active") === "True";
            let categories = this.getAttribute("data-categories").split(",");

            // Fill fields
            document.getElementById("SubCategoryId").value = id;
            document.getElementById("SubCategoryName").value = name;
            document.getElementById("IsActiveCheckbox").checked = isActive;

            // Set dropdown selected values
            let dropdown = document.getElementById("CategoryDropdown");

            for (let i = 0; i < dropdown.options.length; i++) {
                dropdown.options[i].selected = categories.includes(dropdown.options[i].value);
            }

            // Change button text
            document.getElementById("submitBtn").value = "Update";
        });

    });

});
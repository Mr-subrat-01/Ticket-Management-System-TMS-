$(function () {
    getCategories();
    function getCategories() {
        $.ajax({
            url: '/categories',
            method: 'GET',
            success: function (data) {
                $('#categoryTableBody').empty();
                let row = '';
                data.forEach(function (category,i) {
                    row = `
                        <tr>
                            <td>${i + 1}</td>
                            <td>${category.name}</td>
                            <td>${category.description}</td>
                            <td class="text-center"><span class="tms-badge">${category.subcategoryCount}</span></td>
                            <td>
                                <span class="${category.isActive ? "tms-badge-active" : "tms-badge-inactive"}">
                                    ${category.isActive ? "Active" : "InActive"}
                                </span>
                            </td>
                            <td class="d-flex gap-2">
                                <button class="tms-btn edit-btn" data-id=${category.id}><i class="fa-solid fa-pen-to-square"></i></button>
                                <button class="tms-btn delete-btn" data-id=${category.id}><i class="fa-solid fa-trash"></i></button>
                            </td>
                        </tr>
                    `;
                    $('#categoryTableBody').append(row);
                });
            },
        })
    }

    $(document).on("click", "#category-add-btn", function () {
        $("#categoryForm")[0].reset();
        $("#categoryFormTitle").text("Add New Category");
        $("#tms-submit-btn").text("Add");
        $("#cat_id").val("");
        $("#categoryFormModal").modal("show");
    });

    $("#categoryForm").on("submit", function (e) {
        e.preventDefault();
        const categoryId = $("#cat_id").val();
        const type = categoryId ? "PUT" : "POST";
        const data = {
            name: $("#category_name").val().trim(),
            description: $("#description").val().trim(),
            isActive: $("#is_active").is(":checked")
        };
        if (categoryId) {
            data.id = categoryId;
        }
        $.ajax({
            url: "/categories",
            type: type,
            contentType: "application/json",
            data: JSON.stringify(data),
            beforeSend: function () {
                $("#tms-submit-btn").attr("disabled", true);
                $("#tms-submit-btn").text(categoryId ? "Updating..." : "Adding...");
            },
            success: function (response) {
                if (response.success) {
                    $("#tms-submit-btn").text(categoryId ? "Update" : "Add");
                    $("#tms-submit-btn").attr("disabled", false);
                    $("#categoryForm")[0].reset();
                    $("#categoryFormModal").modal("hide");
                    getCategories();
                    showNotification(response.message, "success");
                } else {
                    showNotification("Error Occured", "danger");
                }
            }
            , error: function (err) {
                $("#tms-submit-btn").text(categoryId ? "Update" : "Add");
                $("#tms-submit-btn").attr("disabled", false);
                if (err.responseJSON && err.responseJSON.message) {
                    showNotification(err.responseJSON.message, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });
    $(document).on("click", ".edit-btn", function () {
        const categoryId = $(this).data("id");
        $.ajax({
            url: `/categories/${categoryId}`,
            type: "GET",
            beforeSend: function () {
                $(".loader").css("display", "flex");
            },
            success: function (response) {
                $(".loader").hide();
                if (response) {
                    $("#cat_id").val(response.id);
                    $("#category_name").val(response.name);
                    $("#description").val(response.description);
                    $("#is_active").prop("checked", response.isActive);
                    $("#categoryFormTitle").text("Edit Category");
                    $("#tms-submit-btn").text("Update");
                    $("#categoryFormModal").modal("show");
                } else {
                    showNotification("Category not found", "danger");
                }
            },
            error: function (err) {
                $(".loader").hide();
                if (err.responseJSON && err.responseJSON.message) {
                    showNotification(err.responseJSON.message, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });

    $(document).on("click", ".delete-btn", function () {
        const id = $(this).data("id");
        $("#categoryDeleteModal").data("id", id).modal("show");
    });
    $(document).on("click", "#delete-btn-on-submit", function () {
        const id = $("#categoryDeleteModal").data("id");
        $(this).attr("disabled", true);
        $(this).text("Please wait...");
        $.ajax({
            url: `/categories/${id}`,
            type: "DELETE",
            contentType: "application/json",
            success: function (response) {
                $("#delete-btn-on-submit").attr("disabled", false);
                $("#delete-btn-on-submit").text("Delete");
                $("#categoryDeleteModal").modal("hide");
                if (response.success) {
                    getCategories();
                    showNotification(response.message, "success");
                }
            },
            error: function (err) {
                $("#delete-btn-on-submit").attr("disabled", false);
                $("#delete-btn-on-submit").text("Delete");
                $("#categoryDeleteModal").modal("hide");
                if (err.responseJSON && err.responseJSON.message) {
                    showNotification(err.responseJSON.message, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });
})
$(function () {
    getSubCategories();
    function getSubCategories() {
        $.ajax({
            url: '/subcategories',
            method: 'GET',
            success: function (data) {
                $('#subCategoryTableBody').empty();
                let row = '';
                data.forEach(function (subcategory, i) {
                    row = `
                        <tr>
                            <td>${i + 1}</td>
                            <td>${subcategory.name}</td>
                            <td>${subcategory.description}</td>
                            <td class="text-center"><span class="tms-badge">${subcategory.category}</span></td>
                            <td>
                                <span class="${subcategory.isActive ? "tms-badge-active" : "tms-badge-inactive"}">
                                    ${subcategory.isActive ? "Active" : "InActive"}
                                </span>
                            </td>
                            <td class="d-flex gap-2">
                                <button class="tms-btn edit-btn" data-id=${subcategory.id}><i class="fa-solid fa-pen-to-square"></i></button>
                                <button class="tms-btn delete-btn" data-id=${subcategory.id}><i class="fa-solid fa-trash"></i></button>
                            </td>
                        </tr>
                    `;
                    $('#subCategoryTableBody').append(row);
                });
            },
        })
    }

    $(document).on("click", "#sub-category-add-btn", function () {
        getCategories();
        $("#subCategoryForm")[0].reset();
        $("#subCategoryFormTitle").text("Add New SubCategory");
        $("#sub_cat_id").val("");
        $("#subCategoryFormModal").modal("show");
        $("#tms-submit-btn").text("Add");
    });

    $("#subCategoryForm").on("submit", function (e) {
        e.preventDefault();
        const id = $("#sub_cat_id").val();
        const type = id ? "PUT" : "POST";
        const data = {
            name: $("#sub_category_name").val().trim(),
            description: $("#description").val().trim(),
            categoryId: parseInt($("#category_id").val()),
            isActive: $("#is_active").is(":checked")
        };
        if (id) {
            data.id = id;
        }
        $.ajax({
            url: "/subcategories",
            type: type,
            contentType: "application/json",
            data: JSON.stringify(data),
            beforeSend: function () {
                $("#tms-submit-btn").attr("disabled", true);
                $("#tms-submit-btn").text(id ? "Updating..." : "Adding...");
            },
            success: function (response) {
                if (response.success) {
                    $("#tms-submit-btn").text(id ? "Update" : "Add");
                    $("#tms-submit-btn").attr("disabled", false);
                    $("#subCategoryForm")[0].reset();
                    $("#subCategoryFormModal").modal("hide");
                    getSubCategories();
                    showNotification(response.message, "success");
                } else {
                    showNotification("Error Occured", "danger");
                }
            }
            , error: function (err) {
                $("#tms-submit-btn").text(id ? "Update" : "Add");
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
        getCategories();
        const id = $(this).data("id");
        $.ajax({
            url: `/subcategories/${id}`,
            type: "GET",
            beforeSend: function () {
                $(".loader").css("display", "flex");
            },
            success: function (response) {
                $(".loader").hide();
                if (response) {
                    $("#sub_cat_id").val(response.id);
                    $("#sub_category_name").val(response.name);
                    $("#description").val(response.description);
                    $("#is_active").prop("checked", response.isActive);
                    console.log(response.categoryId);
                    $('#category_id').val(response.categoryId);
                    $("#subCategoryFormTitle").text("Edit SubCategory");
                    $("#tms-submit-btn").text("Update");
                    $("#subCategoryFormModal").modal("show");
                } else {
                    showNotification("SubCategory not found", "danger");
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
        $("#subCategoryDeleteModal").data("id", id).modal("show");
    });
    $(document).on("click", "#delete-btn-on-submit", function () {
        const id = $("#subCategoryDeleteModal").data("id");
        $(this).attr("disabled", true);
        $(this).text("Please wait...");
        $.ajax({
            url: `/subcategories/${id}`,
            type: "DELETE",
            contentType: "application/json",
            success: function (response) {
                $("#delete-btn-on-submit").attr("disabled", false);
                $("#delete-btn-on-submit").text("Delete");
                $("#subCategoryDeleteModal").modal("hide");
                if (response.success) {
                    getSubCategories();
                    showNotification(response.message, "success");
                }
            },
            error: function (err) {
                $("#delete-btn-on-submit").attr("disabled", false);
                $("#delete-btn-on-submit").text("Delete");
                $("#subCategoryDeleteModal").modal("hide");
                if (err.responseJSON && err.responseJSON.message) {
                    showNotification(err.responseJSON.message, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });

    function getCategories() {
        $.ajax({
            url: '/categories',
            method: 'GET',
            success: function (data) {
                $('#category_id').empty();
                $('#category_id').append(new Option("Select Category", ""));
                data.forEach(function (category, i) {
                    $('#category_id').append(new Option(category.name, category.id));
                });
            },
        })
    }

})
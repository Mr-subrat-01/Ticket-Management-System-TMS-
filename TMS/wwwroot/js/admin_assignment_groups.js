$(function () {
    getGroups();
    function getGroups() {
        $.ajax({
            url: '/assignment_groups',
            method: 'GET',
            beforeSend: function () {
                $(".loader").css("display", "flex");
            },
            success: function (data) {
                $(".loader").hide();
                $('#groupsTableBody').empty();
                let row = '';
                data.forEach(function (group, i) {
                    row = `
                        <tr>
                            <td>${i + 1}</td>
                            <td>${group.name}</td>
                            <td>
                                <span class="${group.isActive ? "tms-badge-active" : "tms-badge-inactive"}">
                                    ${group.isActive ? "Active" : "InActive"}
                                </span>
                            </td>
                            <td class="d-flex gap-2">
                                <button class="tms-btn edit-btn" data-id=${group.id}><i class="fa-solid fa-pen-to-square"></i></button>
                                <button class="tms-btn delete-btn" data-id=${group.id}><i class="fa-solid fa-trash"></i></button>
                            </td>
                        </tr>
                    `;
                    $('#groupsTableBody').append(row);
                });
            },
        })
    }

    $(document).on("click", "#department-add-btn", function () {
        $("#departmentOPForm")[0].reset();
        $("#departmentOPFormTitle").text("Add New Department");
        $("#tms-submit-btn").text("Add");
        $("#group_id").val("");
        $("#departmentFormModal").modal("show");
    });

    $("#departmentOPForm").on("submit", function (e) {
        e.preventDefault();
        const groupId = $("#group_id").val();
        const type = groupId ? "PUT" : "POST";
        const data = {
            name: $("#group_name").val().trim(),
            isActive: $("#is_active").is(":checked")
        };
        if (groupId) {
            data.id = groupId;
        }
        $.ajax({
            url: "/assignment_groups",
            type: type,
            contentType: "application/json",
            data: JSON.stringify(data),
            beforeSend: function () {
                $(".loader").css("display", "flex");
                $("#tms-submit-btn").attr("disabled", true);
                $("#tms-submit-btn").text(groupId ? "Updating..." : "Adding...");
            },
            success: function (response) {
                $(".loader").hide();
                if (response.success) {
                    $("#tms-submit-btn").text(groupId ? "Update" : "Add");
                    $("#tms-submit-btn").attr("disabled", false);
                    $("#departmentOPForm")[0].reset();
                    $("#departmentFormModal").modal("hide");
                    getGroups();
                    showNotification(response.message, "success");
                } else {
                    showNotification("Error Occurred", "danger");
                }
            },
            error: function (err) {
                $(".loader").hide();
                $("#tms-submit-btn").text(groupId ? "Update" : "Add");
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
        const groupId = $(this).data("id");
        $.ajax({
            url: `/assignment_groups/${groupId}`,
            type: "GET",
            beforeSend: function () {
                $(".loader").css("display", "flex");
            },
            success: function (response) {
                $(".loader").hide();
                if (response) {
                    $("#group_id").val(response.id);
                    $("#group_name").val(response.name);
                    $("#is_active").prop("checked", response.isActive);
                    $("#departmentOPFormTitle").text("Edit Department");
                    $("#tms-submit-btn").text("Update");
                    $("#departmentFormModal").modal("show");
                } else {
                    showNotification("Department not found", "danger");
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
        $("#departmentDeleteModal").data("id", id).modal("show");
    });

    $(document).on("click", "#delete-btn-on-submit", function () {
        const id = $("#departmentDeleteModal").data("id");
        $(this).attr("disabled", true);
        $(this).text("Please wait...");
        $(".loader").css("display", "flex");
        $.ajax({
            url: `/assignment_groups/${id}`,
            type: "DELETE",
            contentType: "application/json",
            success: function (response) {
                $(".loader").hide();
                $("#delete-btn-on-submit").attr("disabled", false);
                $("#delete-btn-on-submit").text("Delete");
                $("#departmentDeleteModal").modal("hide");
                if (response.success) {
                    getGroups();
                    showNotification(response.message, "success");
                }
            },
            error: function (err) {
                $(".loader").hide();
                $("#delete-btn-on-submit").attr("disabled", false);
                $("#delete-btn-on-submit").text("Delete");
                $("#departmentDeleteModal").modal("hide");
                if (err.responseJSON && err.responseJSON.message) {
                    showNotification(err.responseJSON.message, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });
});
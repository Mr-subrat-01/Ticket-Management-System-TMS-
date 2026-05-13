$(function () {
    fetchProjects();
    function fetchProjects() {
        $.ajax({
            "url": "/root/projects",
            type: "GET",
            beforeSend: function () {
                $(".loader").css("display", "flex");
            },
            success: function (response) {
                $(".loader").hide();
                $("#projectTableBody").html("");
                let row = "";
                if (response.length == 0) {
                    $("#projectTableBody").html('<tr><td colspan="6" class="text-center fw-semibold">No projects found</td></tr>');
                    return;
                }
                response.forEach((project, index) => {
                    row = `<tr>
                        <th scope="row">${index + 1}</th>
                        <td>${project.projectName}</td>
                        <td>${project.description || "NaN"}</td>
                        <td>${project.projectManagerName || "NaN"}</td>
                        <td>${new Date(project.createdAt).toLocaleString("hi-IN")}</td>
                        <td class="d-flex gap-2">
                            <button class="tms-btn edit-btn" data-id=${project.id}><i class="fa-solid fa-pen-to-square"></i></button>
                            <button class="tms-btn delete-btn" data-id=${project.id}><i class="fa-solid fa-trash"></i></button>
                        </td>
                    </tr>`
                    $("#projectTableBody").append(row);
                });
            },
            error: function (err) {
                $(".loader").hide();
                $("#projectTableBody").html('<tr><td colspan="6" class="text-center text-danger">An error occurred. Please try again later</td></tr>');
            }
        })
    }
    $(document).on("click", "#project-add-btn", function () {
        $("#projectOPForm")[0].reset();
        $("#projectFormTitle").text("Add New Project");
        $("#tms-submit-btn").text("Add");
        $("#project_id").val("");
        $("#projectForm").modal("show");
    });

    $("#projectOPForm").on("submit", function (e) {
        e.preventDefault();
        const projectId = $("#project_id").val();
        const type = projectId ? "PUT" : "POST";
        const projectData = {
            projectName: $("#project_name").val().trim(),
            description: $("#description").val().trim(),
            pmId: $("#pm_id").val()
        };
        if(projectId){
            projectData.id = projectId;
        }
        $.ajax({
            url: "/root/projects",
            type: type,
            contentType: "application/json",
            data: JSON.stringify(projectData),
            beforeSend: function () {
                $("#tms-submit-btn").attr("disabled", true);
                $("#tms-submit-btn").text(projectId ? "Updating..." : "Adding...");
            },
            success: function (response) {
                if (response.success) {
                    $("#tms-submit-btn").text(projectId ? "Update" : "Add");
                    $("#tms-submit-btn").attr("disabled", false);
                    $("#projectOPForm")[0].reset();
                    $("#projectForm").modal("hide");
                    fetchProjects();
                    showNotification(response.message, "success");
                } else {
                    showNotification("Error Occured", "danger");
                }
            }
            , error: function (err) {
                $("#tms-submit-btn").text(projectId ? "Update" : "Add");
                $("#tms-submit-btn").attr("disabled", false);
                if (err.responseText) {
                    showNotification(err.responseText, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });
    $(document).on("click", ".edit-btn", function () {
        const projectId = $(this).data("id");
        $.ajax({
            url: `/root/projects/${projectId}`,
            type: "GET",
            beforeSend: function () {
                $(".loader").css("display", "flex");
            },
            success: function (response) {
                $(".loader").hide();    
                if (response) {
                    $("#project_id").val(response.id);
                    $("#project_name").val(response.projectName);
                    $("#description").val(response.description);
                    $("#pm_id").val(response.pmId);
                    $("#projectFormTitle").text("Edit Project");
                    $("#tms-submit-btn").text("Update");
                    $("#projectForm").modal("show");
                } else {
                    showNotification("Project not found", "danger");
                }
            },
            error: function (err) {
                $(".loader").hide();
                if (err.responseText) {
                    showNotification(err.responseText, "danger");
                } else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });
    $(document).on("click", ".delete-btn", function () {
        const projectId = $(this).data("id");   
        $("#projectDeleteModal").data("id", projectId).modal("show");
    });
    $(document).on("click","#delete-btn-on-submit",function(){
        const projectId =$("#projectDeleteModal").data("id");
        $(this).attr("disabled", true);
        $(this).text("Please wait...");
        $.ajax({
            url: `/root/projects/${projectId}`,
            type: "DELETE",
            contentType: "application/json",
            success: function (response) {
                $("#delete-btn-on-submit").attr("disabled", false);
                $("#delete-btn-on-submit").text("Delete");
                $("#projectDeleteModal").modal("hide");
                if (response.success) {
                    fetchProjects();
                    showNotification(response.message, "success");
                }
            },
            error: function (err) {
                $("#delete-btn-on-submit").attr("disabled", false);
                $("#delete-btn-on-submit").text("Delete");
                $("#projectDeleteModal").modal("hide");
                if (err.responseText) {
                    showNotification(err.responseText, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });
});
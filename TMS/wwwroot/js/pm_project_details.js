$(function () {
    $("#assign-user-btn").on("click", function () {
        $('#projectAssignForm').modal('show');
    });

    var pathArray = window.location.pathname.split('/');
    var projectName = pathArray[pathArray.length - 1];
    var project_id = 0;
    fetchCurrentProject(projectName);
    function fetchCurrentProject(projectName) {
        $.ajax({
            url: `/pm/getProjectByName/${projectName}`,
            method: 'get',
            contentType: 'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
            },
            success: function (response) {
                $('.loader').hide();
                if (response) {
                    project_id = response.id;
                    getDeveloperUsers(response.id);
                    getBusinessUsers(response.id);
                    fetchAssignUsers(response.id);
                } else {
                    showNotification("Project not found", "warning");
                }
            },
            error: function (err) {
                $('.loader').hide();
                console.log(err);
                showNotification("An error occurred. Please try again later.", "danger");
            }
        });
    }

    function getDeveloperUsers(id) {
        $.ajax({
            url: `/pm/getUsers/1/${id}`,
            method: 'get',
            contentType: 'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
            },
            success: function (response) {
                $('.loader').hide();

                const options = response.map((o) => ({ label: o.displayName, value: o.userId }));
                VirtualSelect.init({
                    ele: '#developerIds',
                    options: options,
                    multiple: true,
                    placeholder: 'Select Developers here'
                });
            },
            error: function (err) {
                $('.loader').hide();
                showNotification("An error occurred. Please try again later.", "danger");
            }
        });
    }
    function getBusinessUsers(id) {
        $.ajax({
            url: `/pm/getUsers/2/${id}`,
            method: 'get',
            contentType: 'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
            },
            success: function (response) {
                $('.loader').hide();
                const options = response.map((o) => ({ label: o.displayName, value: o.userId }));
                VirtualSelect.init({
                    ele: '#businessUserIds',
                    options: options,
                    multiple: true,
                    placeholder: 'Select Developers here'
                });
            },
            error: function (err) {
                $('.loader').hide();
                showNotification("An error occurred. Please try again later.", "danger");
            }
        });
    }
    $("#projectAssignOPForm").on('submit', function (e) {
        e.preventDefault();
        const user_ids = $("#developerIds").val().concat($("#businessUserIds").val());
        const data = {
            projectId: project_id,
            userIds: user_ids
        };
        $.ajax({
            url: '/pm/assign-project',
            method: 'post',
            contentType: 'application/json',
            beforeSend: function () {
                $("#tms-submit-btn").text("Assigning....");
                $("#tms-submit-btn").prop('disabled', true);
            },
            data: JSON.stringify(data),
            success: function (response) {
                $("#tms-submit-btn").text("Assign");
                $("#tms-submit-btn").prop('disabled', false);
                $("#projectAssignForm").modal('hide');
                $("#projectAssignOPForm")[0].reset();   
                if (response.success) {
                    document.querySelector("#businessUserIds").destroy();
                    document.querySelector("#developerIds").destroy();
                    getDeveloperUsers(project_id);
                    getBusinessUsers(project_id);
                    fetchAssignUsers(project_id);
                    showNotification(response.message, "success");
                } else {
                    showNotification("An error occured", "danger");
                }
            },
            error: function (err) {
                $("#tms-submit-btn").text("Assign");
                $("#tms-submit-btn").prop('disabled', false);
                if (err.responseText) {
                    showNotification(err.responseText, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });

    function fetchAssignUsers() {
        $.ajax({
            url: `/pm/assign-users/${project_id}`,
            method: 'get',
            contentType: 'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
            },
            success: function (response) {
                $("#devUserTableBody").html('');
                $("#bizUserTableBody").html('');
                if (response.success) {
                    $('.loader').hide();
                    console.log(response);
                    if(response.dev_users.length > 0){
                        let devHtml ='';
                        response.dev_users.forEach((user,i)=>{
                            devHtml = `
                                <tr>
                                    <td>${i+1}</td>
                                    <td>${user.fullName}</td>
                                    <td>${user.email}</td>
                                    <td>
                                        <button class="tms-btn delete-btn" data-user-id=${user.userId}><i class="fa-solid fa-trash"></i></button>
                                    </td>
                                </tr>
                            `;
                            $("#devUserTableBody").append(devHtml);
                        });
                    }
                    if(response.biz_users.length > 0){
                        let bizHtml ='';
                        response.biz_users.forEach((user,i)=>{
                            bizHtml = `
                                <tr>
                                    <td>${i+1}</td>
                                    <td>${user.fullName}</td>
                                    <td>${user.email}</td>
                                    <td>
                                        <button class="tms-btn delete-btn"  data-user-id=${user.userId}><i class="fa-solid fa-trash"></i></button>
                                    </td>
                                </tr>
                            `;
                            $("#bizUserTableBody").append(bizHtml);
                        });
                    }
                } else {
                    showNotification("Failed to fetch assign users", "danger")
                }
            },
            error: function (err) {
                $('.loader').hide();
                showNotification("An error occured,try again","danger")
            }
        });
    }

    $(document).on('click', '.delete-btn', function () {
        let userid = $(this).data('user-id');
        $("#assignUserDeleteModal").modal('show');
        $("#delete-btn-on-submit").data('user-id', userid);
    });

    $(document).on('click','#delete-btn-on-submit',function(){
        let userid = $(this).data('user-id');
        $.ajax({
            url: `/pm/remove-assign-user/${project_id}/${userid}`,
            method: 'delete',
            contentType: 'application/json',
            beforeSend: function () {
                $("#delete-btn-on-submit").text("Removing...");
                $("#delete-btn-on-submit").prop('disabled', true);
            },
            success: function (response) {
                $("#delete-btn-on-submit").text("Remove");
                $("#delete-btn-on-submit").prop('disabled', false);
                $("#assignUserDeleteModal").modal('hide');
                if (response.success) {
                    $("#devUserTableBody").html('');
                    $("#bizUserTableBody").html('');
                    document.querySelector("#businessUserIds").destroy();
                    document.querySelector("#developerIds").destroy();
                    getDeveloperUsers(project_id);
                    getBusinessUsers(project_id);
                    fetchAssignUsers(project_id);
                    showNotification(response.message, "success");
                }
                else {
                    showNotification("An error occured", "danger");
                }
            },
            error: function (err) {
                $("#delete-btn-on-submit").text("Remove");
                $("#delete-btn-on-submit").prop('disabled', false);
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
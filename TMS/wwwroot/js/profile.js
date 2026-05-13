$(function () {
    fetchProfileDetails();
    function fetchProfileDetails(type='profile') {
        $.ajax({
            url: '/auth/me',
            method: 'get',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
            },
            success: function (response) {
                $('.loader').hide();
                if (type=='update') {
                    setUpdateFormData(response);
                }else if(type=='password'){
                    setUpdatePasswordData(response);
                } else {
                    setProfileData(response);
                }
            },
            error: function (err) {
                console.log(err);
                $('.loader').hide();
                showNotification('An error occured.Please try again', 'danger');
            }
        })
    }
    $("#edit-profile-btn").on("click", function () {
        $("#profileFormModal").modal("show");
        fetchProfileDetails('update');
    });
    $("#change-password-btn").on("click", function () {
        $("#changePasswordFormModal").modal("show");
        fetchProfileDetails('password');
    });
    function setProfileData(response) {
        $(".user-fullname").text(response.fullName);
        $("#user-email").text(response.email);
        $("#user-phone").text(response.phone);
        $("#user-role").text(response.roleName);
        $("#user-avtar").text(response.fullName.trim().charAt(0).toUpperCase());
    }
    function setUpdateFormData(response) {
        $("#full_name").val(response.fullName);
        $("#phone").val(response.phone);
        $("#user_id").val(response.id);
    }
    function setUpdatePasswordData(response){
        $("#user_id").val(response.id);
    }
    $(document).on('submit', '#profileOPForm', function (e) {
        e.preventDefault();
        const data = {
            userId: $("#user_id").val(),
            fullName: $("#full_name").val(),
            phone: $("#phone").val(),
        };
        $.ajax({
            url: '/auth/update',
            method: 'put',
            data: JSON.stringify(data),
            contentType:'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
                $("#profile-update-btn").attr("disabled", true);
                $("#profile-update-btn").text("Please wait...");
            },
            success: function (response) {
                $('.loader').hide();
                $("#profile-update-btn").attr("disabled", false);
                $("#profile-update-btn").text("Update");
                $("#profileFormModal").modal("hide");
                fetchProfileDetails();
                if (response.success) {
                    showNotification(response.message, 'success');
                } else {
                    showNotification('An error occured.Please try again', 'danger');
                }
            },
            error: function (err) {
                $('.loader').hide();
                $("#profile-update-btn").attr("disabled", false);
                $("#profile-update-btn").text("Update");
                // $("#profileFormModal").modal("hide");
                if (err.responseText) {
                    showNotification(err.responseText, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        })
    })
    $(document).on('submit', '#changePasswordOPForm', function (e) {
        e.preventDefault();
        let password = $("#password").val();
        let confirm_password = $("#confirmPassword").val();
        if(password !== confirm_password){
            showNotification("Password does not match !!","danger");
            return;
        }
        const data = {
            userId: $("#user_id").val(),
            password: $("#password").val(),
        };
        $.ajax({
            url: '/auth/update-password',
            method: 'put',
            data: JSON.stringify(data),
            contentType:'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
                $("#password-update-btn").attr("disabled", true);
                $("#password-update-btn").text("Please wait...");
            },
            success: function (response) {
                $('.loader').hide();
                $("#password-update-btn").attr("disabled", false);
                $("#password-update-btn").text("Update");
                $("#changePasswordFormModal").modal("hide");
                fetchProfileDetails();
                if (response.success) {
                    showNotification(response.message, 'success');
                } else {
                    showNotification('An error occured.Please try again', 'danger');
                }
            },
            error: function (err) {
                $('.loader').hide();
                $("#password-update-btn").attr("disabled", false);
                $("#password-update-btn").text("Update");
                // $("#changePasswordFormModal").modal("hide");
                if (err.responseText) {
                    showNotification(err.responseText, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        })
    })
     $('#togglePassword').on('click', function () {
        const passwordInput = $('#password');
        const type = passwordInput.attr('type') === 'password' ? 'text' : 'password';
        passwordInput.attr('type', type);
        $(this).html(type === 'password'
            ? '<i class="fa fa-eye"></i>'
            : '<i class="fa-solid fa-eye-slash"></i>');
    });
     $('#toggleConfirmPassword').on('click', function () {
        const passwordInput = $('#confirmPassword');
        const type = passwordInput.attr('type') === 'password' ? 'text' : 'password';
        passwordInput.attr('type', type);
        $(this).html(type === 'password'
            ? '<i class="fa fa-eye"></i>'
            : '<i class="fa-solid fa-eye-slash"></i>');
    });
});
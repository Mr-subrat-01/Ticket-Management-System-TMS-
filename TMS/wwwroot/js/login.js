 $(document).ready(function () {
     $('#togglePassword').on('click', function () {
         const passwordInput = $('#Password');
         const type = passwordInput.attr('type') === 'password' ? 'text' : 'password';
         passwordInput.attr('type', type);
         $(this).html(type === 'password'
             ? '<i class="fa fa-eye"></i>'
             : '<i class="fa-solid fa-eye-slash"></i>');
     });
    $("#loginForm").on("submit", function (e) {
        e.preventDefault();
        $("button[type='submit']").attr("disabled", true);
        $("#login-text").text("Logging in...");
        if( $("#Email").val().trim() === "" || $("#Password").val().trim() === "") {
            showNotification("Email and Password are required", "danger", 4000);
            $("button[type='submit']").attr("disabled", false);
            $("#login-text").text("Login");
            return;
        }

        const payload = {
            Email: $("#Email").val(),
            Password: $("#Password").val(),
            RememberMe: $("#RememberMe").is(":checked")
        };

        fetch('/auth/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        })
        .then(async (res) => {
            const data = await res.json().catch(() => ({}));
            if (res.ok && data && data.success) {
                showNotification(data.message || 'Login success redirecting', 'success', 1500);
                
                setTimeout(function () {
                    window.location.href = data.redirect || '/';
                }, 900);
            } else {
                const message = (data && data.message) ? data.message : 'Login failed';
                showNotification(message, 'danger', 4000);
                $("button[type='submit']").attr("disabled", false);
                $("#login-text").text("Login");
            }
        })
        .catch((err) => {
            showNotification('An error occurred while logging in', 'danger', 4000);
            $("button[type='submit']").attr("disabled", false);
            $("#login-text").text("Login");
            console.error('Login error', err);
        });
        return false;
    });
 });
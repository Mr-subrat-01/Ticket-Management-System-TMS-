$(function () {
  const urlParams = new URLSearchParams(window.location.search);
  const token = urlParams.get("token");

  $("#toggleNewPassword").on("click", function () {
    const passwordInput = $("#NewPassword");
    const type =
      passwordInput.attr("type") === "password" ? "text" : "password";
    passwordInput.attr("type", type);
    $(this).html(
      type === "password"
        ? '<i class="fa fa-eye"></i>'
        : '<i class="fa-solid fa-eye-slash"></i>'
    );
  });

  $("#toggleConfirmPassword").on("click", function () {
    const passwordInput = $("#ConfirmPassword");
    const type =
      passwordInput.attr("type") === "password" ? "text" : "password";
    passwordInput.attr("type", type);
    $(this).html(
      type === "password"
        ? '<i class="fa fa-eye"></i>'
        : '<i class="fa-solid fa-eye-slash"></i>'
    );
  });

  $("#resetPasswordForm").on("submit", function (e) {
    e.preventDefault();
    $("button[type='submit']").attr("disabled", true);
    $("#btn-text").text("Resetting...");

    if (!token) {
      showNotification("Invalid or missing token", "danger");
      $("button[type='submit']").attr("disabled", false);
      $("#btn-text").text("Reset Password");
      return;
    }
    if ($("#NewPassword").val() !== $("#ConfirmPassword").val()) {
      showNotification("Passwords do not match", "danger");
      $("button[type='submit']").attr("disabled", false);
      $("#btn-text").text("Reset Password");
      return;
    }
    const payload = {
      Token: token,
      NewPassword: $("#NewPassword").val(),
      ConfirmPassword: $("#ConfirmPassword").val(),
    };
    fetch("/auth/reset-password", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    })
      .then(async (res) => {
        const data = await res.json().catch(() => ({}));
        if (res.ok && data && data.success) {
          $("#btn-text").text("Reset Password");
          showNotification(
            data.message || "Password reset successful, You can now login !",
            "success",
            1500
          );
          setTimeout(function () {
            window.location.href = "/account/index";
          }, 2000);
        } else {
          const message = data && data.message ? data.message : "Reset failed";
          showNotification(message, "danger", 4000);
          $("button[type='submit']").attr("disabled", false);
          $("#btn-text").text("Reset Password");
        }
      })
      .catch((err) => {
        $("button[type='submit']").attr("disabled", false);
        $("#btn-text").text("Reset Password");
        if (err.responseJSON && err.responseJSON.message) {
          showNotification(err.responseJSON.message, "danger");
        } else {
          showNotification(
            "An error occurred. Please try again later.",
            "danger"
          );
        }
      });
    return false;
  });
});

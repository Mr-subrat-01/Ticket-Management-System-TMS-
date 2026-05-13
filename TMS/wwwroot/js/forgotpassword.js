$(document).ready(function () {
  $("#forgotPasswordForm").on("submit", function (e) {
    e.preventDefault();
    $("button[type='submit']").attr("disabled", true);
    $("#btn-text").text("Sending...");

    const payload = {
      Email: $("#Email").val(),
    };

    fetch("/auth/forgotpassword", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    })
      .then(async (res) => {
        const data = await res.json().catch(() => ({}));
        if (res.ok && data && data.success) {
         $("#btn-text").text("Send Reset Link");
          $("#Email").val("");
          showNotification(
            data.message || "Reset link sent, Please check you email !",
            "success",
            1500
          );
        } else {
          const message = data && data.message ? data.message : "failed";
          showNotification(message, "danger", 4000);
          $("button[type='submit']").attr("disabled", false);
          $("#btn-text").text("Send Reset Link");
        }
      })
      .catch((err) => {
        $("button[type='submit']").attr("disabled", false);
        $("#btn-text").text("Send Reset Link");
        if (err.responseJSON && err.responseJSON.message) {
          showNotification(err.responseJSON.message, "danger");
        } else {
          showNotification(
            "An error occurred. Please try again later.",
            "danger"
          );
        }
      });
  });
});

$(function () {
  $(document).on("click", ".close-ticket-btn", function () {
    const ticketNumber = $(this).data("id");
    $("#ticketNumber").val(ticketNumber);
    $("#closureNote").val(""); // clear previous note
    $("#closureModal").modal("show");
  });

  $("#complete-submit-btn").on("click", function () {
    const ticketNumber = $("#ticketNumber").val();
    const closureNote = $("#closureNote").val().trim();

    if (closureNote === "") {
      showNotification("Please enter a closure note.", "warning");
      return;
    }

    $.ajax({
      url: "/tickets/close",
      method: "POST",
      contentType: "application/json",
      data: JSON.stringify({ ticketNumber, closureNote }),

      beforeSend: function () {
        $(".loader").css("display", "flex");
        $("#complete-submit-btn").prop("disabled", true).text("Processing...");
      },
      success: function (response) {
        $(".loader").hide();
        if (response.success) {
          $("#closureModal").modal("hide");
          showNotification("Ticket closed successfully!", "success");
          if (typeof fetchTickets === "function") fetchTickets();
        } else {
          showNotification("Error Occured", "danger");
        }
      },
      error: function (err) {
        $(".loader").hide();
        $("#complete-submit-btn").attr("disabled", false);
        if (err.responseJSON && err.responseJSON.message) {
          showNotification(err.responseJSON.message, "danger");
        } else {
          showNotification(
            "An error occurred. Please try again later.",
            "danger"
          );
        }
      },
      complete: function () {
        $("#complete-submit-btn").prop("disabled", false).text("Submit");
      },
    });
  });
});

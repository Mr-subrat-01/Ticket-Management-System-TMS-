$(function () {
  function fetchDevelopers() {
    fetch(`/dev/${currentProjectId}`)
      .then((response) => response.json())
      .then((devs) => {
        if (devs) {
          $("#developer_id").html(
            '<option value="" disabled selected>Select Developer</option>'
          );
          devs.forEach((dev) => {
            $("#developer_id").append(
              `<option value="${dev.userId}">${dev.displayName}</option>`
            );
          });
        } else {
          $("#developer_id").html(
            '<option value="" disabled selected>No developers found</option>'
          );
        }
      })
      .catch((error) => {
        console.error("Error fetching developers:", error);
        showNotification(
          "An error occurred while fetching developers.",
          "danger"
        );
      });
  }
  $(document).on("click", "#assign-to-dev-btn", function () {
    const modal = new bootstrap.Modal(
      document.getElementById("assignOtherDevModal")
    );
    modal.show();
  });
  $("#assignOtherDevModal").on("shown.bs.modal", function () {
    fetchDevelopers();
  });

  $(document).on("click", "#assign-dev-confirm-btn", function () {
    const selectedDevId =  $("#developer_id").val()?.trim() || "";
    const rootCause = $("#rootCauseAnalysis").val() || "";
    if (!rootCause || rootCause.trim().length === 0) {
      showNotification("Please enter root cause analysis.", "danger");
      return;
    }
    if (rootCause.length > 3000) {
      showNotification(
        "Root cause analysis cannot exceed 3000 characters.",
        "danger"
      );
      return;
    }
    const data = {
      ticketNumber: currentTicketNumber,
      rootCauseAnalysis: rootCause,
    };
    const idNum = parseInt(selectedDevId, 10);
    if (!idNum || idNum <= 0) {
      showNotification(
        "Please select a developer to assign the ticket.",
        "danger"
      );
      return;
    } else {
      data.developerId = idNum;
    }
     
    $.ajax({
      type: "post",
      url: "/dev/tickets-assign-force",
      contentType: "application/json",
      data: JSON.stringify(data),
      beforeSend: function () {
        $(".loader").css("display", "flex");
        $("#assign-dev-confirm-btn").attr("disabled", true);
        $("#assign-dev-confirm-btn").text("Please wait");
      },
      success: function (response) {
        $("#assign-dev-confirm-btn").attr("disabled", false);
        $("#assign-dev-confirm-btn").text("Submit");
        if (response.success) {
          $("#assignOtherDevModal").modal("hide");
          showNotification(response.message, "success");
          fetchCurrentTicketDetails(currentTicketNumber);
        } else {
          showNotification(
            "An error occurred. Please try again later.",
            "danger"
          );
        }
      },
      error: function (err) {
        $("#assign-dev-confirm-btn").attr("disabled", false);
        $("#assign-dev-confirm-btn").text("Submit");
        $(".loader").hide();
        if (err.responseText) {
          showNotification(err.responseText, "danger");
        } else {
          showNotification(
            "An error occurred. Please try again later.",
            "danger"
          );
        }
      },
    });
  });


});

let canClosesureRequest = true;
var currentProjectId = null;
$(function () {
  var pathArray = window.location.pathname.split("/");
  var currentTicketNumber = pathArray[pathArray.length - 1];
  fetchCurrentTicketDetails(currentTicketNumber);
  function fetchCurrentTicketDetails(ticket_number) {
    $.ajax({
      url: `/tickets/${ticket_number}`,
      method: "get",
      contentType: "application/json",
      beforeSend: function () {
        $(".loader").css("display", "flex");
      },
      success: function (response) {
        $(".loader").hide();
        if (response && response.data) {
          currentProjectId = response.data.projectId;
          if(response.data.ticketHistories.length >0){
            renderHistory(response.data.ticketHistories);
          }
          if (
            response.isAssignToYou &&
            response.data.status.toLowerCase() !== "resolved" &&
            response.data.status.toLowerCase() !== "closure pending"
          ) {
            $("#mark-complete-ticket-btn").show();
          } else {
            $("#mark-complete-ticket-btn").hide();
          }
          if (
            !response.isAssignToYou &&
            response.data.status.toLowerCase() === "open"
          ) {
            $("#take-ticket-btn").show();
          } else {
            $("#take-ticket-btn").hide();
          }
          if (response.isAssignToYou && response.isRequester) {
            canClosesureRequest = false;
          }
         
          if (!$("#tms-ticket-closureNote").length) {
            $(".tms-ticket-details-box")
              .first()
              .append(
                `<div class="mt-3"><h5>Closure Note </h5><div id="tms-ticket-closureNote" class="tms-info-value"></div></div>`
              );
          }
          $("#tms-ticket-closureNote").text(
            response.data.closureNotes || "NaN"
          );
          $("#tms-attachments-grid").html("");
          $("#tms-ticket-title").text(response.data.title);
          $("#tms-ticket-priority")
            .html(
              `<i class="fas fa-exclamation-circle me-1"></i> ${response.data.priority} Priority`
            )
            .addClass(`tms-priority-${response.data.priority.toLowerCase()}`);
          $("#tms-ticket-status")
            .html(`<i class="fas fa-circle me-1"></i> ${response.data.status}`)
            .addClass(
              `tms-status-${response.data.status
                .toLowerCase()
                .replace(/ /g, "-")}`
            );
          $("#tms-ticket-project-name").text(response.data.projectName);
          $("#tms-ticket-description").text(response.data.description);
          $("#tms-ticket-createdby").text(response.data.createdBy);
          $("#tms-ticket-assignto").text(
            `${response.data.assignedToName}` || "Not assigned yet"
          );
          if (response.data.assignedAt) {
            $("#tms-ticket-assignto").append(
              ` at ${new Date(response.data.assignedAt).toLocaleString(
                "hi-IN"
              )}`
            );
          }
          $("#tms-ticket-createdat").text(
            new Date(response.data.createdAt).toLocaleString("hi-IN")
          );
          if (response.data.attachments) {
            let attachments = response.data.attachments.split(",");
            attachments.forEach((img, i) => {
              $("#tms-attachments-grid").append(`
                <a href="${img}" 
                    data-fancybox="attachments" 
                    data-caption="Attachment ${i + 1}" 
                    class="tms-attachment-link m-1">
                        <i class="fas fa-image"></i> Attachment ${i + 1}
                    </a>
            `);
            });
          }

          $("#tms-ticket-number").text(response.data.ticketNumber);
          $("#tms-ticket-q-priority").text(response.data.priority);
          $("#tms-ticket-q-status").text(response.data.status);
          if (response.data.resolutionTime && response.data.resolvedAt) {
            $(".resolved-data").css("display", "flex");
            $("#tms-ticket-q-resolved-at").text(
              new Date(response.data.resolvedAt).toLocaleString("hi-IN")
            );
            $("#tms-ticket-q-resolution-time").text(
              response.data.resolutionTime
            );
          }
          $("#tms-ticket-category").text(response.data.categoryName);
          $("#tms-ticket-subcategory").text(response.data.subCategoryName);
          $("#tms-ticket-issuetype").text(response.data.issueTypeName);
        } else {
          window.location.href = "/";
          showNotification("Ticket not found", "warning");
        }
      },
      error: function (err) {
        $(".loader").hide();
        console.log(err);
        showNotification(
          "An error occurred. Please try again later.",
          "danger"
        );
      },
    });
  }
  $("#wantToAssignAnother").on("change", function () {
    if (this.checked) {
      $("#assign-developer-section").show();
      $("#developer_id").attr("required", true);
      fetchDevelopers();
    } else {
      $("#assign-developer-section").hide();
      $("#developer_id").attr("required", false);
    }
  });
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

  $(document).on("click", "#take-ticket-btn", function () {
    const modal = new bootstrap.Modal(document.getElementById("takeModal"));
    modal.show();
  });

  $(document).on("click", "#assign-btn-on-confirm", function () {
    $.ajax({
      type: "post",
      url: "/dev/tickets/" + currentTicketNumber,
      contentType: "application/json",
      beforeSend: function () {
        $(".loader").css("display", "flex");
        $("#assign-btn-on-confirm").attr("disabled", true);
        $("#assign-btn-on-confirm").text("Please wait");
      },
      success: function (response) {
        $("#assign-btn-on-confirm").attr("disabled", false);
        $("#assign-btn-on-confirm").text("Confirm");
        if (response.success) {
          $("#takeModal").modal("hide");
          showNotification(response.message);
          fetchCurrentTicketDetails(currentTicketNumber);
        } else {
          showNotification(
            "An error occurred. Please try again later.",
            "danger"
          );
        }
      },
      error: function (err) {
        $("#assign-btn-on-confirm").attr("disabled", false);
        $("#assign-btn-on-confirm").text("Confirm");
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

  $("#mark-complete-ticket-btn").click(function () {
    $("#resolutionModal").modal("show");
  });
  $("#complete-submit-btn").click(function () {
    const days = parseInt($("#days").val()) || 0;
    const hours = parseInt($("#hours").val()) || 0;
    const minutes = parseInt($("#minutes").val()) || 0;
    const rootCause = $("#rootCauseAnalysis").val() || "";
    if (days === 0 && hours === 0 && minutes === 0) {
      showNotification("Please enter a valid time.", "danger");
      return;
    }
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
      timeTaken: `${days} days ${hours} hours ${minutes} minutes`,
      rootCauseAnalysis: rootCause,
    };
    if ($("#wantToAssignAnother").is(":checked")) {
      const userId = $("#developer_id").val()?.trim() || "";
      const idNum = parseInt(userId, 10);
      if (!idNum || idNum <= 0) {
        showNotification(
          "Please select a developer to assign the ticket.",
          "danger"
        );
        return;
      } else {
        data.developerId = idNum;
      }
    }
    if(!canClosesureRequest && !$("#wantToAssignAnother").is(":checked")){
      showNotification(
        "As you are the requester of this ticket, you cannot close it directly. Please assign it to another developer for closure.",'warning');
      return;
    }

    $.ajax({
      type: "post",
      url: canClosesureRequest && !$("#wantToAssignAnother").is(":checked")
        ? "/dev/request-closure/"
        : "/dev/tickets-reassign",
      contentType: "application/json",
      data: JSON.stringify(data),
      beforeSend: function () {
        $(".loader").css("display", "flex");
        $("#complete-submit-btn").attr("disabled", true);
        $("#complete-submit-btn").text("Please wait");
      },
      success: function (response) {
        $("#complete-submit-btn").attr("disabled", false);
        $("#complete-submit-btn").text("Submit");
        if (response.success) {
          $("#resolutionModal").modal("hide");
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
        $("#complete-submit-btn").attr("disabled", false);
        $("#complete-submit-btn").text("Submit");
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

  $("#resolutionModal").on("hidden.bs.modal", function () {
    $("#days, #hours, #minutes").val(0);
  });
});

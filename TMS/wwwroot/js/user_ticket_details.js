var pathArray = window.location.pathname.split("/");
var currentTicketNumber = pathArray[pathArray.length - 1];
var currentProjectId = null;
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
        if (
          response.data.status == "Closed" ||
          response.data.status == "Resolved"
        ) {
          $("#assign-to-dev-btn").remove();
        }
        currentProjectId = response.data.projectId;
        if (response.data.ticketHistories.length > 0) {
          renderHistory(response.data.ticketHistories);
        }
        $("#confirm-closure-btn").remove();
        if (
          !response.data.closureConfirmed &&
          response.isRequester && (response.data.status || "").toLowerCase().replace(/\s|-/g, "") ==="closurepending"
        ) {
          if ($(".tms-action-buttons").length) {
            $(".tms-action-buttons").append(`
                              <button class="tms-action-btn tms-btn-primary" id="confirm-closure-btn">Confirm Closure</button>
                          `);
          }
        }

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
            ` at ${new Date(response.data.assignedAt).toLocaleString("hi-IN")}`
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
                                      <i class="fas fa-image"></i> Attachment ${
                                        i + 1
                                      }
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
          $("#tms-ticket-q-resolution-time").text(response.data.resolutionTime);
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
      showNotification("An error occurred. Please try again later.", "danger");
      if (err.status === 401) {
        window.location.href = "/";
      }
    },
  });
}
$(function () {
  fetchCurrentTicketDetails(currentTicketNumber);
});

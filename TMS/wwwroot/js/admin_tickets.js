function fetchTickets() {
  $.ajax({
    url: `/root/tickets`,
    method: "get",
    contentType: "application/json",
    beforeSend: function () {
      $(".loader").css("display", "flex");
    },
    success: function (response) {
      $(".loader").hide();
      $("#ticketsTableBody").html("");
      let row = "";
      if (response.length > 0) {
        response.forEach(function (ticket, i) {
          row = `
                          <tr>
                              <td>${i + 1}</td>
                              <td><a class="ticket-link" href="/ticket/index/${
                                ticket.ticketNumber
                              }">${ticket.ticketNumber}</a></td>
                              <td>${ticket.projectName}</td>
                              <td>${ticket.title}</td>
                              <td><span class="tms-priority-badge tms-priority-${ticket.priority
                                .toLowerCase()
                                .replace(/ /g, "-")}">${
            ticket.priority
          }</span></td>
                              <td><span class="tms-status-badge tms-status-${ticket.status
                                .toLowerCase()
                                .replace(/ /g, "-")}">${
            ticket.status
          }</span></td>
                              <td>${new Date(ticket.createdAt).toLocaleString(
                                "hi-IN"
                              )}</td>
                              <td> 
                               ${
                                ticket.status.toLowerCase() !== "closed" && ticket.status.toLowerCase() !== "resolved"
                                    ? `
                                  <button class="tms-transparent-btn " type="button" id="dropdownMenuButton1" data-bs-toggle="dropdown" aria-expanded="false">
                                          <i class="fa-solid fa-ellipsis-vertical"></i>
                                  </button>
                                 
                                  <ul class="dropdown-menu" aria-labelledby="dropdownMenuButton1">
                                      <div class="d-flex flex-column gap-2 p-2 align-items-start">
                                          <button class="tms-transparent-btn close-ticket-btn" type="button" data-id="${ticket.ticketNumber}">Close Ticket</button>
                                      </div>
                                  </ul>
                                  `
                                      : `NaN`
                                  }
                              </td>
                          </tr>
                      `;
          $("#ticketsTableBody").append(row);
        });
      } else {
        row = `
                  <tr>
                  <td colspan="7" class="text-center">Tickets not found</td>
                  </tr>
                  `;

        $("#ticketsTableBody").append(row);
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
$(function () {
  fetchTickets();
});

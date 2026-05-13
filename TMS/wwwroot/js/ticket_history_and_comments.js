const actionDotMap = {
  "New Ticket Raised": "tms-dot-success",
  "Ticket Assigned": "tms-dot-primary",
  "Ticket Re-assigned": "tms-dot-warning",
  "Closure Requested": "tms-dot-info",
  "Ticket Re-Opened": "tms-dot-danger",
  "Ticket Resolved": "tms-dot-success",
};

const statusClassMap = {
  Open: "tms-history-status-open",
  "In Progress": "tms-history-status-progress",
  "Closure Pending": "tms-history-status-closure",
  "Re-Opened": "tms-history-status-reopened",
  Resolved: "tms-history-status-resolved",
};

function formatDateTime(dateStr) {
  const date = new Date(dateStr);
  return date.toLocaleString("en-IN", {
    day: "2-digit",
    month: "short",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  });
}

function toggleCollapse(id) {
  const body = document.getElementById(`body-${id}`);
  const chevron = document.getElementById(`chevron-${id}`);

  body.classList.toggle("tms-show");
  chevron.classList.toggle("tms-expanded");
}

function renderHistory(ticketHistory) {
  const container = document.getElementById("historyContainer");
  const lastIndex = ticketHistory.length - 1;
 $("#historyContainer").html("");
  ticketHistory.forEach((item, index) => {
    const isCurrent = index === lastIndex;

    const historyItem = document.createElement("div");
    historyItem.className = "tms-history-item";

    let html = `
                    <div class="tms-timeline-dot ${
                      actionDotMap[item.actionType] || "tms-dot-primary"
                    } ${isCurrent ? "tms-dot-current" : ""}"></div>
                    
                    <div class="tms-collapse-header ${
                      isCurrent ? "tms-current" : ""
                    }" onclick="toggleCollapse(${item.id})">
                        <div class="tms-header-left">
                            <div class="tms-header-title">
                            <div>
                                <span class="tms-action-text">${
                                  item.actionType
                                }</span>
                                ${
                                  isCurrent
                                    ? '<span class="tms-current-badge">CURRENT</span>'
                                    : ""
                                }
                                    </div>
                                <span class="tms-timestamp-text">
                                        <i class="fa-regular fa-clock"></i>
                                        ${formatDateTime(item.createdAt)}
                                    </span>
                            </div>
                            <div class="tms-status-compact">

                `;

    if (item.oldStatus || item.newStatus) {
      if (item.oldStatus) {
        html += `<span class="tms-status-pill-sm ${
          statusClassMap[item.oldStatus]
        }">${item.oldStatus}</span>`;
      }
      if (item.oldStatus && item.newStatus) {
        html +=
          '<i class="fa-solid fa-arrow-right" style="font-size: 0.7rem;"></i>';
      }
      if (item.newStatus) {
        html += `<span class="tms-status-pill-sm ${
          statusClassMap[item.newStatus]
        }">${item.newStatus}</span>`;
      }
      //   html += '<span style="margin: 0 0.25rem;">•</span>';
    }

    html += `
                                
                            </div>
                        </div>
                       <i class="fa-solid fa-chevron-down tms-chevron ${
                         isCurrent ? "tms-expanded" : ""
                       }" id="chevron-${item.id}"></i>
                    </div>
                    
                    <div class="tms-collapse-body ${
                      isCurrent ? "tms-show" : ""
                    }" id="body-${item.id}">
                        <div class="tms-collapse-content">
                `;

    if (item.chnagedBy || item.assignedTo || item.resolutionTime) {
      html += '<div class="tms-details-grid">';

      if (item.chnagedBy) {
        html += `
                            <div class="tms-detail-item">
                                <div class="tms-detail-label">Changed By</div>
                                <div class="tms-detail-content">
                                    <i class="fa-solid fa-user tms-icon-user"></i>
                                    ${item.chnagedBy}
                                </div>
                            </div>
                        `;
      }

      if (item.assignedTo) {
        html += `
                            <div class="tms-detail-item">
                                <div class="tms-detail-label">Assigned To</div>
                                <div class="tms-detail-content">
                                   <i class="fa-solid fa-user-check tms-icon-user"></i>
                                    ${item.assignedTo}
                                </div>
                            </div>
                        `;
      }

      if (item.resolutionTime) {
        html += `
                            <div class="tms-detail-item">
                                <div class="tms-detail-label">Resolution Time</div>
                                <div class="tms-detail-content">
                                    <i class="fa-solid fa-stopwatch tms-icon-time"></i>
                                    ${item.resolutionTime}
                                </div>
                            </div>
                        `;
      }

      html += "</div>";
    }

    if (item.rootCauseAnalysis) {
      html += `
                        <div class="tms-rca-section">
                            <div class="tms-rca-label">Root Cause Analysis</div>
                            <div class="tms-rca-text">${item.rootCauseAnalysis}</div>
                        </div>
                    `;
    }

    html += `
                        </div>
                    </div>
                `;

    historyItem.innerHTML = html;
    container.appendChild(historyItem);
  });
}

$(function () {
  var pathArray = window.location.pathname.split("/");
  var currentTicketNumber = pathArray[pathArray.length - 1];
  var canvaModal = document.getElementById("chatCanvas");

  $("#communicate-btn").on("click", function () {
    const chatOffCanvas = new bootstrap.Offcanvas(canvaModal);
    chatOffCanvas.show();
  });

  canvaModal.addEventListener("shown.bs.offcanvas", function (event) {
    fetchComments(currentTicketNumber).then(() => {
      scrollToBottomChat();
    });
  });
  $("#sendBtn").click(function () {
    sendMessage();
  });
  $("#chatInput").keypress(function (e) {
    if (e.keyCode === 13) {
      e.preventDefault();
      sendMessage();
    }
  });
  function sendMessage() {
    var msg = $("#chatInput").val().trim();
    if (msg !== "") {
      $("#chatBody").append(
        $("#chatBody").append(
          ` <div class="tms-message-bubble me">
                    <div class="tms-message-avtar">${username
                      .trim()
                      .charAt(0)
                      .toUpperCase()}</div>
                    <span class="tms-message">${msg}</span>
                </div>`
        )
      );
      $("#chatInput").val("");
      scrollToBottomChat();
      const data = {
        ticketNumber: currentTicketNumber,
        comment: msg,
      };
      $.ajax({
        url: "/tickets/comments",
        method: "post",
        data: JSON.stringify(data),
        contentType: "application/json",
        beforeSend: function () {
          $("#sendBtn").attr("disabled", true);
        },
        success: function (response) {
          $("#sendBtn").attr("disabled", false);
          if (response.success) {
            // showNotification(response.message, 'success');
            if ($(".tms-empty-message").length) {
              $(".tms-empty-message").remove();
            }
          } else {
            showNotification(
              "An error occurred. Please try again later.",
              "danger"
            );
          }
        },
        error: function (err) {
          $("#sendBtn").attr("disabled", false);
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
    }
  }
  function scrollToBottomChat() {
    var $chatBody = $("#chatBody");
    $chatBody.scrollTop($chatBody[0].scrollHeight);
    console.log($chatBody[0].scrollHeight);
  }

  function fetchComments(ticketNumber) {
    $("#chatBody").html("");
    return $.ajax({
      url: "/tickets/comments/" + ticketNumber,
      method: "get",
      contentType: "application/json",
      beforeSend: function () {
        $(".loader").css("display", "flex");
      },
      success: function (response) {
        $(".loader").hide();
        if (response.length > 0) {
          response.forEach((comment, i) => {
            $("#chatBody").append(
              ` <div class="tms-message-bubble ${
                comment.isYourComment ? "me" : ""
              }">
                                <div class="tms-message-avtar" title="${
                                  comment.commentedByName
                                }">${comment.commentedByName
                .charAt(0)
                .toUpperCase()}</div>
                                <span class="tms-message">${
                                  comment.comment
                                }</span>
                            </div>`
            );
          });
        } else {
          $("#chatBody").append(
            `<div class="tms-empty-message">No comments found</div>`
          );
        }
      },
      error: function (err) {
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
  }
});

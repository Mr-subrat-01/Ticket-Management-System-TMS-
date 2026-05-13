$(function () {
    var pathArray = window.location.pathname.split('/');
    var projectName = pathArray[pathArray.length - 1];
    var project_id = 0;
    const maxSize = 5 * 1024 * 1024;
    const allowedExtensions = ["png", "jpg", "jpeg"];
    fetchCurrentProject(projectName);

    $("#new-ticket-btn").on("click", function () {
        $("#newTicketForm").modal("show");
    });
   
    function fetchCurrentProject(projectName) {
        $.ajax({
            url: `/user/getProjectByName/${projectName}`,
            method: 'get',
            contentType: 'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
            },
            success: function (response) {
                $('.loader').hide();
                if (response) {
                    project_id = response.id;
                    $("#projectId").val(project_id);
                    fetchTickets();
                } else {
                    window.location.href = '/';
                    showNotification("Project not found", "warning");
                }
            },
            error: function (err) {
                $('.loader').hide();
                console.log(err);
                showNotification("An error occurred. Please try again later.", "danger");
            }
        });
    }
    $("#newTicketOPForm").on("submit", function (e) {
        e.preventDefault();
        const files = $("#files")[0].files;
        
        if (files.length == 0) {
            showNotification("Attachment is required..", "danger");
            return;
        }
        if (files.length > 3) {
            showNotification("Only 3 files are allowed..", "danger");
            return;
        }
        for (let file of files) {
            const ext = file.name.split('.').pop().toLowerCase();
            if (!allowedExtensions.includes(ext)) {
                showNotification(`File ${file.name} has invalid extension`,'danger');
                showNotification('Only png,jpg and jpeg files are allowed','danger');
                return;
            }
            if (file.size > maxSize) {
                showNotification(`File ${file.name} exceeds 5MB`, "danger");
                return;
            }
        }
        const formData = new FormData($("#newTicketOPForm")[0]);
        $.ajax({
            url:'/user/tickets',
            method: 'post',
            processData: false,
            contentType: false,
            data: formData,
            beforeSend: function () {
                $("#tms-submit-btn").attr("disabled", true);
                $("#tms-submit-btn").text("Please wait");
            },
            success: function (response) {
                $("#tms-submit-btn").attr("disabled", false);
                $("#tms-submit-btn").text("Raise Ticket");
                if (response.success) {
                    $("#newTicketOPForm")[0].reset(); 
                    $("#newTicketForm").modal('hide');
                    showNotification(response.message, "success");
                    fetchTickets();
                } else {
                    showNotification("An error occured", "danger");
                }
            },
            error: function (err) {
                console.log(err)
                $("#tms-submit-btn").attr("disabled", false);
                $("#tms-submit-btn").text("Raise Ticket");
                if (err.responseText) {
                    showNotification(err.responseText, "danger");
                }
                else {
                    showNotification("An error occurred. Please try again later.", "danger");
                }
            }
        });
    });

    function fetchTickets() {
        $.ajax({
            url: `/user/tickets/${project_id}`,
            method: 'get',
            contentType: 'application/json',
            beforeSend: function () {
                $('.loader').css('display', 'flex');
            },
            success: function (response) {
                $('.loader').hide();
                $("#ticketsTableBody").html('');
                let row = '';
                if (response.length > 0 ) {
                    console.log(response);
                    response.forEach(function(ticket, i) {
                        row = `
                            <tr>
                                <td>${i + 1}</td>
                                <td><a class="ticket-link" href="/ticket/index/${ticket.ticketNumber}">${ticket.ticketNumber}</a></td>
                                <td>${ticket.title}</td>
                                <td><span class="tms-priority-badge tms-priority-${ticket.priority.toLowerCase().replace(/ /g, "-")}">${ticket.priority}</span></td>
                                <td><span class="tms-status-badge tms-status-${ticket.status.toLowerCase().replace(/ /g, "-")}">${ticket.status}</span></td>
                                <td>${new Date(ticket.createdAt).toLocaleString('hi-IN')}</td>
                            </tr>
                        `;
                        console.log(ticket.title);
                        $("#ticketsTableBody").append(row);
                    })
                } else {
                     row= `
                    <tr>
                    <td colspan="6" class="text-center">Tickets not found</td>
                    </tr>
                    `;
                    $("#ticketsTableBody").append(row);
                }
            },
            error: function (err) {
                $('.loader').hide();
                console.log(err);
                showNotification("An error occurred. Please try again later.", "danger");
            }
        });
    }
});
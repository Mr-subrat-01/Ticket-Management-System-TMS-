$(function () {
    fetchTickets();
    function fetchTickets() {
        $.ajax({
            url: `/dev/tickets`,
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
                    response.forEach(function(ticket, i) {
                        row = `
                            <tr>
                                <td>${i + 1}</td>
                                <td><a class="ticket-link" href="/ticket/index/${ticket.ticketNumber}">${ticket.ticketNumber}</a></td>
                                <td>${ticket.projectName}</td>
                                <td>${ticket.title}</td>
                                <td><span class="tms-priority-badge tms-priority-${ticket.priority.toLowerCase().replace(/ /g, "-")}">${ticket.priority}</span></td>
                                <td><span class="tms-status-badge tms-status-${ticket.status.toLowerCase().replace(/ /g, "-")}">${ticket.status}</span></td>
                                <td>${new Date(ticket.createdAt).toLocaleString('hi-IN')}</td>
                            </tr>
                        `;
                        $("#ticketsTableBody").append(row);
                    })
                } else {
                    row= `
                    <tr>
                    <td colspan="7" class="text-center">Tickets not found</td>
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
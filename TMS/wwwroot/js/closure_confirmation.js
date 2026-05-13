$(function () {
    $(document).on('click', '#confirm-closure-btn', function () {
        const modal = new bootstrap.Modal(document.getElementById('confirmClosureModal'));
        modal.show();
    });
    $(document).on('click', '#confirm-closure-submit-btn', function () {
        const closureNote = $('#closureNote').val() || '';
        if (!closureNote || closureNote.trim().length === 0) {
            showNotification('Please enter a closure note.', 'danger');
            return;
        }
        const data = { ticketNumber: currentTicketNumber, closureNote: closureNote, isConfirmed: true };
        $.ajax({
            type: 'post',
            url: '/user/tickets/confirm-closure',
            contentType: 'application/json',
            data: JSON.stringify(data),
            beforeSend: function () {
                $('.loader').css('display', 'flex');
                $('#confirm-closure-submit-btn').attr('disabled', true).text('Please wait');
            },
            success: function (response) {
                $('#confirm-closure-submit-btn').attr('disabled', false).text('Confirm Closure');
                if (response && response.success) {
                    $('#confirmClosureModal').modal('hide');
                    showNotification(response.message || 'Closure confirmed', 'success');
                    fetchCurrentTicketDetails(currentTicketNumber);
                } else {
                    showNotification('An error occurred. Please try again later.', 'danger');
                }
            },
            error: function (err) {
                $('#confirm-closure-submit-btn').attr('disabled', false).text('Confirm Closure');
                $('.loader').hide();
                if (err.responseText) showNotification(err.responseText, 'danger');
                else showNotification('An error occurred. Please try again later.', 'danger');
            }
        });
    });
    $(document).on('click', '#reject-closure-submit-btn', function () {
        const closureNote = $('#closureNote').val() || '';
        if (!closureNote || closureNote.trim().length === 0) {
            showNotification('Please enter a note explaining why closure is rejected.', 'danger');
            return;
        }
        const data = { ticketNumber: currentTicketNumber, closureNote: closureNote, isConfirmed: false };
        $.ajax({
            type: 'post',
            url: '/user/tickets/confirm-closure',
            contentType: 'application/json',
            data: JSON.stringify(data),
            beforeSend: function () {
                $('.loader').css('display', 'flex');
                $('#reject-closure-submit-btn').attr('disabled', true).text('Please wait');
            },
            success: function (response) {
                $('#reject-closure-submit-btn').attr('disabled', false).text('Reject Closure');
                if (response && response.success) {
                    $('#confirmClosureModal').modal('hide');
                    showNotification(response.message || 'Closure rejection sent', 'warning');
                     fetchCurrentTicketDetails(currentTicketNumber);
                } else {
                    showNotification('An error occurred. Please try again later.', 'danger');
                }
            },
            error: function (err) {
                $('#reject-closure-submit-btn').attr('disabled', false).text('Reject Closure');
                $('.loader').hide();
                if (err.responseText) showNotification(err.responseText, 'danger');
                else showNotification('An error occurred. Please try again later.', 'danger');
            }
        });
    });
});
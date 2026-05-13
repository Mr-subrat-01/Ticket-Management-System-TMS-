$(function () {
    $.getJSON("/root/dashboard", function (response) {
        $("#total_users").text(response.totalUsers);
        $("#total_tickets").text(response.totalTickets);
        $("#total_devs").text(response.totalDevs);
        $("#total_pms").text(response.totalPMs);
        $("#total_end_users").text(response.totalEndUsers);
        $("#total_projects").text(response.totalProjects);
    }).fail(function (err) {
        console.log(err);
        showNotification("An error occurred. Please try again later.", "danger");
    }).always(function () {
        $('.loader').hide();
    });

});
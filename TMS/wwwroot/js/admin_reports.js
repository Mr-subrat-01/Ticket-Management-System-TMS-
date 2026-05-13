$(function () {
    let currentReportType = "project";

    $('#actionDropdownBtn').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        const $dropdown = $('#actionDropdownMenu');
        if ($dropdown.hasClass('tms-show')) {
            $dropdown.removeClass('tms-show');
        } else {
            $dropdown.addClass('tms-show');
        }
    });
    $(document).on('click', function (e) {
        if (!$(e.target).closest('.tmsActionDropdownn').length) {
            $('#actionDropdownMenu').removeClass('tms-show');
        }
    });
    $('.tms-toggle-btn').on("click" , function () {
        var reportType = $(this).data('report');
        currentReportType = reportType;
        $('.tms-toggle-btn').removeClass('active');
        $(this).addClass('active');
        if (reportType === 'project') {
            $('.tms-toggle-slider').css('left', '6px');
        } else {
            $('.tms-toggle-slider').css('left', 'calc(50% + 0px)');
        }

        $('.report-content').removeClass('active');

        $('#' + reportType + '-report').addClass('active');
        loadInitialReport();
    });

    $("#load-report").on("click", function () {
        const fromdate = $("#fromDate").val();
        const todate = $("#toDate").val();
        if (currentReportType == "project") {
            getProjectWiseReport(fromdate, todate);
        } else {
            getTicketWiseReport(fromdate, todate);
        }
    });
    function getProjectWiseReport(fromdate, todate) {
        $.getJSON("/root/projectwise-report", { fromDate: fromdate, toDate: todate })
            .done(function (data) {
                $("#projectReportTableBody").html('');
                if (data.length == 0) {
                    $("#projectReportTableBody").append(`
                    <tr>
                        <td colspan="6" class="text-center">No Data Found</td>
                    </tr>
                    `);
                } else {
                    $.each(data, function (i, item) {
                        $("#projectReportTableBody").append(`
                        <tr>
                            <td>${i + 1}</td>
                            <td>${item.projectName}</td>
                            <td>${item.totalTickets}</td>
                            <td>${item.openTtickets}</td>
                            <td>${item.inProgressTickets}</td>
                            <td>${item.resolvedTickets}</td>
                        </tr>
                        `);
                    })
                }
            })
            .fail(function () {
                showNotification("Failed to load project report");
            });
    }
    function getTicketWiseReport(fromdate, todate) {
        $.getJSON("/root/ticketwise-report", { fromDate: fromdate, toDate: todate })
            .done(function (data) {
                console.log("Ticket Report:", data);
                $("#ticketReportTableBody").html('');
                if (data.length == 0) {
                    $("#ticketReportTableBody").append(`
                    <tr>
                        <td colspan="6" class="text-center">No Data Found</td>
                    </tr>
                    `);
                } else {
                    $.each(data, function (i, item) {
                        $("#ticketReportTableBody").append(`
                        <tr>
                            <td>${i + 1}</td>
                            <td>#${item.ticketNumber}</td>
                            <td>${item.title}</td>
                            <td>${item.projectName}</td>
                            <td><span  class="tms-status-badge tms-status-${item.status.toLowerCase().replace(/ /g, "-")}">${item.status}</span></td>
                            <td>${new Date(item.createdAt).toLocaleString('hi-IN')}</td>
                        </tr>
                        `);
                    })
                }
            })
            .fail(function () {
                showNotification("Failed to load ticket report");
            });
    }

    loadInitialReport();
    function loadInitialReport() {
        const today = new Date();
        const firstDay = new Date(today.getFullYear(), today.getMonth(), 1);
        const fromdate = firstDay.toLocaleDateString('en-CA'); // yyyy-MM-dd
        const todate = today.toLocaleDateString('en-CA');
        $("#fromDate").val(fromdate);
        $("#toDate").val(todate);
        if (currentReportType === "project") {
            getProjectWiseReport(fromdate, todate);
        } else {
            getTicketWiseReport(fromdate, todate);
        }
    }

    $(".tms-dropdown-action-item").on("click", function () {
        const format = $(this).data('format');
        const fromDate = $("#fromDate").val();
        const toDate = $("#toDate").val();
        window.location = `/root/export-report?reportType=${currentReportType}&format=${format}&fromDate=${fromDate}&toDate=${toDate}`;
    });
});
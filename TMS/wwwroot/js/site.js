$(document).ready(function () {
    $('#userDropdownBtn').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        const $dropdown = $('#userDropdownMenu');
        if ($dropdown.hasClass('tms-show')) {
            $dropdown.removeClass('tms-show');
        } else {
            $dropdown.addClass('tms-show');
        }
    });
    $(document).on('click', function (e) {
        if (!$(e.target).closest('.tms-user-dropdown').length) {
            $('#userDropdownMenu').removeClass('tms-show');
        }
        if (!$(e.target).closest('#mobileMenuBtn').length) {
            $('#tmsNavMenu').removeClass('tms-show');
             $('#mobileMenuBtn').html('☰');
        }
    });

    $('#mobileMenuBtn').on('click', function () {
        $('#tmsNavMenu').toggleClass('tms-show');

        const isOpen = $('#tmsNavMenu').hasClass('tms-show');
        $(this).html(isOpen ? '✕' : '☰');
    });
    $('.tms-nav-link').on('click', function () {
        $('#tmsNavMenu').removeClass('tms-show');
        $('#mobileMenuBtn').html('☰');
    });
});
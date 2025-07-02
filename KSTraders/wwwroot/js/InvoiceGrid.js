$(document).ready(function () {
    // Toastr configuration
    toastr.options = {
        closeButton: true,
        progressBar: true,
        positionClass: "toast-top-center",
        timeOut: "3000"
    };

    // Reusable function to reload the invoice grid via AJAX
    function reloadGrid() {
        var formData = $('#filterForm').serialize();
        $.ajax({
            url: '/Invoice/FilterInvoice',
            type: 'GET',
            data: formData,
            success: function (result) {
                $('#invoiceGrid').html(result);
            },
            error: function () {
                toastr.error('Failed to reload invoice grid.');
            }
        });
    }

    // Search button → reload grid with current filters
    $('#searchBtn').on('click', function (e) {
        e.preventDefault();
        reloadGrid();
    });

    // Clear button → reset filters & reload
    $('#clearBtn').on('click', function (e) {
        e.preventDefault();
        $('#filterForm')[0].reset();
        reloadGrid();
    });

    // Toggle Active/Inactive → update status then reload grid
    $('#invoiceGrid').on('click', '.toggle-active-btn', function () {
        const button = $(this);
        const id = button.data('id');
        const isActive = button.data('active') === true || button.data('active') === 'true';
        const token = button.data('token');
        const action = isActive ? 'deactivate' : 'activate';

        showConfirmation(`Are you sure you want to ${action} this invoice?`, function () {
            $.ajax({
                url: '/Invoice/ToggleActive',
                type: 'POST',
                headers: {
                    'RequestVerificationToken': token,
                    'X-Requested-With': 'XMLHttpRequest'
                },
                data: { id: id, isActive: isActive },
                success: function (response) {
                    if (response.success) {
                        toastr.success(`Invoice ${isActive ? 'Deactivated' : 'Activated'} successfully.`);
                        setTimeout(reloadGrid, 500);
                    } else {
                        toastr.error(response.message || 'Failed to toggle status.');
                    }
                },
                error: function () {
                    toastr.error('Server error while toggling status.');
                }
            });
        });
    });



});

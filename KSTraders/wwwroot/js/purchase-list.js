$(document).ready(function () {
    function reloadGrid() {
        $.ajax({
            url: '/Purchase/FilterPurchase',
            type: 'GET',
            data: $('#filterForm').serialize(),
            success: function (result) {
                $('#purchaseGrid').html(result);
            },
            error: function () {
                toastr.error('Failed to reload purchase list.');
            }
        });
    }

    $('#searchBtn').on('click', reloadGrid);

    $('#clearBtn').on('click', function () {
        $('#filterForm')[0].reset();
        reloadGrid();
    });

    let toggleTarget = null;

    $('#purchaseGrid').on('click', '.toggle-active-btn', function () {
        toggleTarget = $(this);
        const isActive = toggleTarget.data('active') === true || toggleTarget.data('active') === 'true';

        $('#confirmationMessage').text(`Are you sure you want to ${isActive ? 'inactivate' : 'activate'} this purchase?`);
        $('#confirmationModal').modal('show');
    });

    $('#btnConfirmYes').off('click').on('click', function () {
        if (!toggleTarget) return;

        const id = toggleTarget.data('id');
        const isActive = toggleTarget.data('active') === true || toggleTarget.data('active') === 'true';

        $.ajax({
            url: '/Purchase/ToggleActive',
            type: 'POST',
            data: { id: id, isActive: isActive },
            success: function (response) {
                if (response.success) {
                    toastr.success(`Purchase ${response.newStatus ? 'activated' : 'deactivated'} successfully.`);
                } else {
                    toastr.error(response.message || 'Failed to toggle status.');
                }
            },
            error: function () {
                toastr.error('Server error while toggling status.');
            },
            complete: function () {
                $('#confirmationModal').modal('hide');
                reloadGrid();
                toggleTarget = null;
            }
        });
    });
});

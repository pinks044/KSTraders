$(document).ready(function () {
    // Toastr configuration
    toastr.options = {
        closeButton: true,
        progressBar: true,
        positionClass: "toast-top-center",
        timeOut: "3000"
    };

    // Helper to reload the grid via AJAX
    function reloadGrid() {
        var formData = $('#filterForm').serialize();
        $.ajax({
            url: '/Supplier/FilterSupplier',
            type: 'GET',
            data: formData,
            success: function (result) {
                $('#supplierGrid').html(result);
            },
            error: function () {
                toastr.error('Failed to reload supplier grid.');
            }
        });
    }

    // Search button: reload with current filters
    $('#searchBtn').on('click', function () {
        reloadGrid();
    });

    // Clear button: reset filters and reload
    $('#clearBtn').on('click', function () {
        $('#filterForm')[0].reset();
        reloadGrid();
    });

    // Toggle Active/Inactive (delegated from the grid container)
    let supplierToggleTarget = null;

    $('#supplierGrid').on('click', '.toggle-active-btn', function () {
        supplierToggleTarget = $(this);
        const isActive = supplierToggleTarget.data('active') === true || supplierToggleTarget.data('active') === 'true';
        const message = `Are you sure you want to ${isActive ? 'inactivate' : 'activate'} this record?`;

        $('#confirmationMessage').text(message);
        $('#confirmationModal').modal('show');
    });

    // On confirm
    $('#btnConfirmYes').off('click').on('click', function () {
        if (!supplierToggleTarget) return;

        const id = supplierToggleTarget.data('id');
        const isActive = supplierToggleTarget.data('active') === true || supplierToggleTarget.data('active') === 'true';

        $.ajax({
            url: '/Supplier/ToggleActive',
            type: 'POST',
            data: { id: id, isActive: isActive },
            success: function (response) {
                if (response.success) {
                    const newStatus = response.newStatus;
                    const iconPath = newStatus ? '/images/active-icon.svg' : '/images/inactive-icon.svg';

                    supplierToggleTarget.find('img').attr('src', iconPath);
                    supplierToggleTarget.data('active', newStatus);

                    toastr.success(`Supplier ${newStatus ? 'Activated' : 'Deactivated'} successfully.`);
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
                supplierToggleTarget = null;
            }
        });
    });


    // Optional: other buttons on the page
    $('#btnClear').on('click', function () {
        $('form')[0].reset();
    });

    $('#saveSupplierBtn').on('click', function (e) {
        if (!confirm('Are you sure you want to save this Supplier?')) {
            e.preventDefault();
        }
    });
});

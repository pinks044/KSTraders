// buyer.js

// Debounced search
let debounceTimer;
function debouncedSearch() {
    clearTimeout(debounceTimer);
    debounceTimer = setTimeout(() => {
        document.getElementById("filterForm").submit();
    }, 500);
}

// Toggle buyer status
$(document).ready(function () {
    $('.toggle-buyer-active-btn').on('click', function () {
        const button = $(this);
        const buyerId = button.data('id');
        const isActive = button.data('active') === true || button.data('active') === 'true';

        $('#confirmationMessage').text(`Are you sure you want to ${isActive ? 'deactivate' : 'activate'} this buyer?`);
        $('#confirmationModal').modal('show');

        $('#btnConfirmYes').off('click').on('click', function () {
            $('#confirmationModal').modal('hide');

            $.ajax({
                url: '/Buyer/ToggleStatus',
                type: 'POST',
                data: { id: buyerId, isActive: !isActive }, // ← FIXED: flip value
                success: function (response) {
                    if (response.success) {
                        toastr.success(`Buyer ${response.newStatus ? 'activated' : 'deactivated'} successfully.`);
                        setTimeout(() => {
                            location.reload(); // Refresh grid
                        }, 500);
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




$(document).ready(function () {
    toastr.options = {
        "closeButton": true,
        "progressBar": true,
        "positionClass": "toast-top-center",
        "timeOut": "3000"
    };

    $(document).on('click', '.toggle-active-btn', function () {
        const button = $(this);
        const id = button.data('id');
        const isActive = button.data('active') === true || button.data('active') === 'true';
        const token = button.data('token');

        $.ajax({
            url: '/Invoice/ToggleActive',
            type: 'POST',
            headers: {
                'RequestVerificationToken': token,
                'X-Requested-With': 'XMLHttpRequest'
            },
            data: {
                id: id,
                isActive: isActive
            },
            success: function (response) {
                const newStatus = isActive ? "Deactivated" : "Activated";
                toastr.success(`Invoice ${newStatus} successfully.`);
                setTimeout(() => location.reload(), 1500);
            },
            error: function (xhr) {
                toastr.error("Failed to update invoice status.");
            }
        });
    });

});

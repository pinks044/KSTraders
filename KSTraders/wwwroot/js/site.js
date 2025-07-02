// common toggle code
let toggleCallback = null;

function showConfirmation(message, confirmCallback) {
    $('#confirmationMessage').text(message);
    toggleCallback = confirmCallback;
    $('#confirmationModal').modal('show');
}

$(document).on('click', '#btnConfirmYes', function () {
    if (typeof toggleCallback === 'function') {
        toggleCallback();
    }
    $('#confirmationModal').modal('hide');
});

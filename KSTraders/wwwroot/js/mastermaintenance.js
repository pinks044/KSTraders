$(document).ready(function () {
    // Initialize dropdown change handler
    $('#ddlMasterMaintenanceConfig').on('change', function () {
        onchangeddlMasterMaintenanceConfig();
    });
});

function onchangeddlMasterMaintenanceConfig() {
    const selectedValue = $('#ddlMasterMaintenanceConfig').val();

    // Hide all section divs
    $('#dvUnitConfigGrid').hide();
    $('#divTransportAdd').hide(); // Optional: only if #divTransportAdd exists

    // Show based on selected value
    if (selectedValue === "1") {
        $('#dvUnitConfigGrid').show();
        BindUnitGrid();
    } else if (selectedValue === "2") {
        $('#divTransportAdd').show();
    }
}

function BindUnitGrid() {
    const isActive = $('#chkUnitActiveOnly').is(':checked');

    $.ajax({
        url: '/MasterMaintenance/GetUnits',
        type: 'GET',
        data: { isActive: isActive },
        success: function (data) {
            console.log("Unit Data:", data); // Add this

            let html = '';
            let count = 0;

            data.forEach(item => {
                console.log("Unit Row:", item); // And this

                html += `
            <tr>
                <td><input type="checkbox" ${item.isActive ? 'checked' : ''} disabled /></td>
                <td>${item.unitName}</td>
                <td>${item.unitDescription}</td>
                <td>
                    <input type="number" class="form-control form-control-sm sequence-input" 
                        value="${item.sequenceNo}" data-id="${item.unitId}" />
                </td>
            </tr>`;
                count++;
            });

            $('#tblUnitGrid tbody').html(html);
            $('#unitTotalCount strong').text(count);
        },
        error: function () {
            toastr.error("Failed to load Unit grid.");
        }
    });
}

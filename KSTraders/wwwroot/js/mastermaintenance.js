$(document).ready(function () {
    // Dropdown change handler
    $('#ddlMasterMaintenanceConfig').on('change', function () {
        onchangeddlMasterMaintenanceConfig();
    });

    // Add Unit button click opens modal
    $('#btnAddUnit').click(function () {
        $.get('/MasterMaintenance/LoadUnitForm', function (html) {
            // Set the modal title first
            $('#unitModalLabel').text('Add Unit');

            // Inject the form content
            $('#divUnitConfigAdd').html(html);

            // Clear fields (optional: depends on what LoadUnitForm returns)
            $('#UnitId').val(0);
            $('#UnitName').val('');
            $('#UnitDescription').val('');

            // Show the modal (no timeout needed unless you're debugging async issues)
            $('#unitModal').modal('show');
        });
    });

    // Add Transport button click opens modal
    $('#btnAddTransport').click(function () {
        $.get('/MasterMaintenance/LoadTransportForm', function (html) {
            // Inject HTML into modal body
            $('#divTransportConfigAdd').html(html);

            // Set modal title
            $('#transportModalLabel').text('Add Transport');

            // Reset form fields (if LoadTransportForm doesn't already return blank inputs)
            $('#TransportId').val(0);
            $('#TransportName').val('');
            $('#ContactPerson').val('');
            $('#MobileNumber').val('');
            $('#Email').val('');
            $('#AddressLine1').val('');
            $('#AddressLine2').val('');
            $('#City').attr('data-selected', '').val('');
            $('#State').attr('data-selected', '').val('');
            $('#Pincode').val('');
            $('#Country').attr('data-selected', '').val('');

            if (typeof initializeLocationAutofill === 'function') {
                initializeLocationAutofill({
                    countrySelector: '#Country',
                    stateSelector: '#State',
                    citySelector: '#City',
                    pincodeSelector: '#Pincode'
                });
            }

            // Show modal
            $('#transportModal').modal('show');
        });
    });



});

// Handle Master dropdown
function onchangeddlMasterMaintenanceConfig() {
    const selectedValue = $('#ddlMasterMaintenanceConfig').val();
    $('#dvUnitConfigGrid, #btnAddUnit').hide();
    $('#dvTransportConfigGrid, #btnAddTransport').hide();

    if (selectedValue === "1") {
        $('#btnAddUnit').show();
        BindUnitGrid();
    } else if (selectedValue === "2") {
        $('#btnAddTransport').show();
        BindTransportGrid();
    }
}

//
// #region Unit Methods
//

function BindUnitGrid() {
    $('#unitLoader').show();
    const isActive = $('#chkUnitActiveOnly').is(':checked');
    $.ajax({
        url: '/MasterMaintenance/GetUnits',
        type: 'GET',
        data: { isActive: isActive },
        success: function (data) {
            let html = '';
            let count = 0;

            data.forEach(item => {
                const editIcon = `<img src="/images/edit-icon.svg" title="Edit Unit" style="width:16px; height:18px; cursor:pointer;" onclick="editUnit(${item.UnitId})" />`;
                const statusIcon = item.IsActive
                    ? `<img src="/images/active-icon.svg" title="Deactivate" style="width:18px; height:16px; cursor:pointer;" onclick="toggleActive(${item.UnitId}, false)" />`
                    : `<img src="/images/inactive-icon.svg" title="Activate" style="width:18px; height:16px; cursor:pointer;" onclick="toggleActive(${item.UnitId}, true)" />`;

                html += `
                    <tr>
                        <td class="text-center align-middle">
                            <div class="d-flex justify-content-center align-items-center gap-2">
                                ${editIcon}
                                ${statusIcon}
                            </div>
                        </td>
                        <td class="align-middle">${item.UnitName}</td>
                        <td class="align-middle">${item.UnitDescription}</td>
                        <td class="align-middle">
                            <input type="number" class="form-control form-control-sm sequence-input"
                                   value="${item.SequenceNo}" data-id="${item.UnitId}" />
                        </td>
                    </tr>`;
                count++;
            });
            $('#unitLoader').hide();
            $('#tblUnitGrid tbody').html(
                count > 0 ? html : '<tr><td colspan="4" class="text-center">No records found.</td></tr>'
            );

            $('#unitTotalCount strong').text(count);
            $('#dvUnitConfigGrid').show();

            $('#tblUnitGrid tbody').sortable({
                helper: fixWidthHelper,
                update: function (event, ui) {
                    const $movedRow = ui.item;
                    const unitId = $movedRow.find('.sequence-input').data('id');
                    const oldOrder = parseInt($movedRow.find('.sequence-input').attr('value'));
                    const newOrder = $movedRow.index() + 1;

                    if (oldOrder !== newOrder) {
                        updateUnitDisplayOrder(unitId, oldOrder, newOrder);
                        $movedRow.find('.sequence-input')
                            .val(newOrder)
                            .attr('value', newOrder);
                    }
                }
            });

            function fixWidthHelper(e, ui) {
                ui.children().each(function () {
                    $(this).width($(this).width());
                });
                return ui;
            }

            $('#tblUnitGrid').off('change', '.sequence-input').on('change', '.sequence-input', function () {
                const $input = $(this);
                const unitId = $input.data('id');
                const oldOrder = parseInt($input.attr('value'));
                const newOrder = parseInt($input.val());

                if (!isNaN(newOrder) && oldOrder !== newOrder) {
                    updateUnitDisplayOrder(unitId, oldOrder, newOrder);
                } else {
                    $input.val(oldOrder);
                }
            });
        },
        error: function () {
            toastr.error("Failed to load Unit grid.");
            $('#tblUnitGrid tbody').html('<tr><td colspan="4" class="text-center text-danger">Failed to load data.</td></tr>');
            $('#unitTotalCount strong').text('0');
            $('#dvUnitConfigGrid').show();
        }
    });
}

function toggleActive(unitId, isActive) {
    const message = isActive ? "Are you sure you want to activate this record?" : "Are you sure you want to inactivate this record?";
    showConfirmation(message, function () {
        const userId = $('#loggedInUserId').val();
        $.ajax({
            url: '/MasterMaintenance/UpdateUnitStatus',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ unitId: unitId, isActive: isActive, loggedInUserId: userId }),
            success: function (res) {
                res.success ? toastr.success(res.message) : toastr.error(res.message);
                BindUnitGrid();
            },
            error: function () {
                toastr.error("Something went wrong while updating status.");
            }
        });
    });
}

function saveUnit() {
    const unitName = $('#UnitName').val().trim();
    const unitDesc = $('#UnitDescription').val().trim();

    if (unitName === '') {
        toastr.warning("Unit Name is required.");
        $('#UnitName').focus();
        return;
    }

    if (unitDesc === '') {
        toastr.warning("Unit Description is required.");
        $('#UnitDescription').focus();
        return;
    }

    const unit = {
        UnitId: $('#UnitId').val(),
        UnitName: unitName,
        UnitDescription: unitDesc
    };
    const $btn = $('#btnSaveUnit');
    $btn.html('<span class="spinner-border spinner-border-sm"></span> Saving...').prop('disabled', true);

    $.ajax({
        url: '/MasterMaintenance/SaveUnit',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(unit),
        success: function (res) {
            if (res.success) {
                toastr.success(res.message);
                $('#unitModal').modal('hide');
                BindUnitGrid();
            } else {
                toastr.error(res.message);
            }
        },
        error: function () {
            toastr.error("An error occurred while saving the unit.");
        },
        complete: function () {
            $btn.html('Save').prop('disabled', false);
        }
    });
}

function editUnit(unitId) {
    $.get('/MasterMaintenance/GetUnitById', { id: unitId }, function (data) {
        $.get('/MasterMaintenance/LoadUnitForm', function (html) {
            $('#divUnitConfigAdd').html(html);
            setTimeout(function () {
                $('#unitModalLabel').text('Edit Unit');
                $('#UnitId').val(data.UnitId);
                $('#UnitName').val(data.UnitName);
                $('#UnitDescription').val(data.UnitDescription);
                $('#unitModal').modal('show');
            }, 100);
        });
    });
}

function toggleUnitSearch() {
    const $searchRow = $('#unitSearchRow');
    if ($searchRow.is(':visible')) {
        $searchRow.slideUp('fast');
    } else {
        $searchRow.slideDown('fast', function () {
            $('#txtUnitSearch').val('').focus();
            filterUnitGrid();
        });
    }
}

$(document).on('click', function (e) {
    const $target = $(e.target);
    const isInsideSearch = $target.closest('#unitSearchRow').length > 0;
    const isSearchIcon = $target.hasClass('bi-search');

    if (!isInsideSearch && !isSearchIcon) {
        $('#unitSearchRow').slideUp('fast');
    }
});

function filterUnitGrid() {
    const search = $('#txtUnitSearch').val().toLowerCase();
    $('#tblUnitGrid tbody tr').each(function () {
        const unit = $(this).find('td:eq(1)').text().toLowerCase();
        const desc = $(this).find('td:eq(2)').text().toLowerCase();
        const match = unit.includes(search) || desc.includes(search);
        $(this).toggle(match);
    });
}

function updateUnitDisplayOrder(unitId, oldOrder, newOrder) {
    $.post('/MasterMaintenance/UpdateUnitDisplayOrder', {
        unitId: unitId,
        oldSeq: oldOrder,
        newSeq: newOrder
    })
        .done(function (res) {
            res.success ? toastr.success(res.message) : toastr.error(res.message || "Failed to update unit order.");
            BindUnitGrid();
        })
        .fail(function () {
            toastr.error("Server error while updating unit order.");
        });
}

//
// #endregion
// #region Transport Methods
//
function BindTransportGrid() {
    const isActive = $('#chkTransportActiveOnly').is(':checked');
    $('#transportLoader').show();

    $.ajax({
        url: '/MasterMaintenance/GetTransports',
        type: 'GET',
        data: { isActive: isActive },
        success: function (data) {
            let html = '';
            let count = 0;

            data.forEach(item => {
                const editIcon = `<img src="/images/edit-icon.svg" title="Edit" style="width:16px; height:18px; cursor:pointer;" onclick="editTransport(${item.TransportId})" />`;
                const statusIcon = item.IsActive
                    ? `<img src="/images/active-icon.svg" title="Deactivate" style="width:18px; height:16px; cursor:pointer;" onclick="toggleTransportStatus(${item.TransportId}, false)" />`
                    : `<img src="/images/inactive-icon.svg" title="Activate" style="width:18px; height:16px; cursor:pointer;" onclick="toggleTransportStatus(${item.TransportId}, true)" />`;

                html += `
                    <tr>
                        <td class="text-center align-middle">
                            <div class="d-flex justify-content-center align-items-center gap-2">
                                ${editIcon}
                                ${statusIcon}
                            </div>
                        </td>
                        <td class="align-middle">${item.TransportName}</td>
                        <td class="align-middle">${item.ContactPerson ?? ''}</td>
                        <td class="align-middle">${item.MobileNumber ?? ''}</td>
                        <td class="align-middle">${item.Email ?? ''}</td>
                        <td class="align-middle">${item.City ?? ''}</td>
                        <td class="align-middle">
                            <input type="number" class="form-control form-control-sm sequence-input"
                                   value="${item.SequenceNo}" data-id="${item.TransportId}" />
                        </td>
                    </tr>`;
                count++;
            });

            $('#transportLoader').hide();
            $('#tblTransportGrid tbody').html(
                count > 0 ? html : '<tr><td colspan="7" class="text-center">No records found.</td></tr>'
            );
            $('#transportTotalCount strong').text(count);
            $('#dvTransportConfigGrid').show();

            // Enable drag-and-drop reordering
            $('#tblTransportGrid tbody').sortable({
                helper: fixWidthHelper,
                update: function (event, ui) {
                    let updateCount = 0;

                    const rows = $('#tblTransportGrid tbody tr');
                    const total = rows.length;
                    let processed = 0;

                    rows.each(function (index) {
                        const $input = $(this).find('.sequence-input');
                        const id = $input.data('id');
                        const oldSeq = parseInt($input.attr('value'));
                        const newSeq = index + 1;

                        if (oldSeq !== newSeq) {
                            updateCount++;
                            updateTransportDisplayOrder(id, oldSeq, newSeq, function (success) {
                                processed++;
                                if (success) {
                                    $input.val(newSeq).attr('value', newSeq);
                                }

                                if (processed === updateCount && updateCount > 0) {
                                    toastr.success("Display order updated successfully.");
                                }
                            });
                        }
                    });
                }

            });

            // Helper to preserve column widths while dragging
            function fixWidthHelper(e, ui) {
                ui.children().each(function () {
                    $(this).width($(this).width());
                });
                return ui;
            }

            // Manual sequence input change
            $('#tblTransportGrid').off('change', '.sequence-input').on('change', '.sequence-input', function () {
                const $input = $(this);
                const transportId = $input.data('id');
                const oldOrder = parseInt($input.attr('value'));
                const newOrder = parseInt($input.val());

                if (!isNaN(newOrder) && oldOrder !== newOrder) {
                    updateTransportDisplayOrder(transportId, oldOrder, newOrder, function (success) {
                        if (success) {
                            $input.attr('value', newOrder);
                            toastr.success("Display order updated successfully.");
                            BindTransportGrid(); // Refresh to show updated order
                        } else {
                            $input.val(oldOrder);
                            toastr.error("Failed to update display order.");
                        }
                    });
                } else {
                    $input.val(oldOrder); // Reset if invalid
                }
            });
        },
        error: function () {
            toastr.error("Failed to load Transport grid.");
            $('#tblTransportGrid tbody').html('<tr><td colspan="7" class="text-center text-danger">Failed to load data.</td></tr>');
            $('#transportTotalCount strong').text('0');
            $('#dvTransportConfigGrid').show();
        }
    });
}


function saveTransport() {
    const transport = {
        TransportId: $('#TransportId').val(),
        TransportName: $('#TransportName').val().trim(),
        ContactPerson: $('#ContactPerson').val().trim(),
        MobileNumber: $('#MobileNumber').val().trim(),
        Email: $('#Email').val().trim(),
        AddressLine1: $('#AddressLine1').val().trim(),
        AddressLine2: $('#AddressLine2').val().trim(),
        City: $('#City').val().trim(),
        State: $('#State').val().trim(),
        Pincode: $('#Pincode').val().trim(),
        Country: $('#Country').val().trim()
    };

    if (transport.TransportName === "") {
        toastr.warning("Transport Name is required.");
        $('#TransportName').focus();
        return;
    }

    const $btn = $('#btnSaveTransport'); // ✅ Define the button
    $btn.html('<span class="spinner-border spinner-border-sm"></span> Saving...').prop('disabled', true);

    $.ajax({
        url: '/MasterMaintenance/SaveTransport',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(transport),
        success: function (res) {
            if (res.success) {
                toastr.success(res.message);
                $('#transportModal').modal('hide');
                BindTransportGrid();
            } else {
                toastr.error(res.message);
            }
        },
        error: function () {
            toastr.error("An error occurred while saving the transport.");
        },
        complete: function () {
            $btn.html('Save').prop('disabled', false);
        }
    });
}


function editTransport(transportId) {
    $.get('/MasterMaintenance/GetTransportById', { id: transportId }, function (data) {
        $.get('/MasterMaintenance/LoadTransportForm', function (html) {
            $('#divTransportConfigAdd').html(html);
            setTimeout(function () {
                $('#transportModalLabel').text('Edit Transport');
                $('#TransportId').val(data.TransportId);
                $('#TransportName').val(data.TransportName);
                $('#ContactPerson').val(data.ContactPerson);
                $('#MobileNumber').val(data.MobileNumber);
                $('#Email').val(data.Email);
                $('#AddressLine1').val(data.AddressLine1);
                $('#AddressLine2').val(data.AddressLine2);
                $('#City').attr('data-selected', data.City || '').val(data.City || '');
                $('#State').attr('data-selected', data.State || '').val(data.State || '');
                $('#Pincode').val(data.Pincode);
                $('#Country').attr('data-selected', data.Country || '').val(data.Country || '');

                if (typeof initializeLocationAutofill === 'function') {
                    initializeLocationAutofill({
                        countrySelector: '#Country',
                        stateSelector: '#State',
                        citySelector: '#City',
                        pincodeSelector: '#Pincode'
                    });
                }

                $('#transportModal').modal('show');
            }, 100);
        });
    });
}

function toggleTransportStatus(transportId, isActive) {
    const message = isActive
        ? "Are you sure you want to activate this transport?"
        : "Are you sure you want to deactivate this transport?";

    showConfirmation(message, function () {
        const userId = $('#loggedInUserId').val();

        $.ajax({
            url: '/MasterMaintenance/UpdateTransportStatus',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ transportId: transportId, isActive: isActive, loggedInUserId: userId }),
            success: function (res) {
                if (res.success) {
                    toastr.success(res.message);
                    BindTransportGrid();
                } else {
                    toastr.error(res.message);
                }
            },
            error: function () {
                toastr.error("Something went wrong while updating status.");
            }
        });
    });
}
// Toggle Transport Search Row
function toggleTransportSearch() {
    const $searchRow = $('#transportSearchRow');
    if ($searchRow.is(':visible')) {
        $searchRow.slideUp('fast');
    } else {
        $searchRow.slideDown('fast', function () {
            $('#txtTransportSearch').val('').focus();
            filterTransportGrid();
        });
    }
}

// Hide transport search row on outside click
$(document).on('click', function (e) {
    const $target = $(e.target);
    const isInsideSearch = $target.closest('#transportSearchRow').length > 0;
    const isSearchIcon = $target.hasClass('bi-search');

    if (!isInsideSearch && !isSearchIcon) {
        $('#transportSearchRow').slideUp('fast');
    }
});

// Filter Transport Grid
function filterTransportGrid() {
    const search = $('#txtTransportSearch').val().toLowerCase();

    $('#tblTransportGrid tbody tr').each(function () {
        const name = $(this).find('td:eq(1)').text().toLowerCase();
        const contact = $(this).find('td:eq(2)').text().toLowerCase();
        const city = $(this).find('td:eq(3)').text().toLowerCase();

        const match = name.includes(search) || contact.includes(search) || city.includes(search);
        $(this).toggle(match);
    });
}

function updateTransportDisplayOrder(transportId, oldSeq, newSeq, callback) {
    $.post('/MasterMaintenance/UpdateTransportDisplayOrder', {
        transportId: transportId,
        oldSeq: oldSeq,
        newSeq: newSeq
    })
        .done(function (res) {
            if (typeof callback === 'function') {
                callback(res.success);
            }
        })
        .fail(function () {
            if (typeof callback === 'function') {
                callback(false);
            }
        });
}


//
// #endregion
//""

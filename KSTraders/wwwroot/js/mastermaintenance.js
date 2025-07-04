$(document).ready(function () {
    // Dropdown change handler
    $('#ddlMasterMaintenanceConfig').on('change', function () {
        onchangeddlMasterMaintenanceConfig();
    });

    // Add Unit button click opens modal
    $('#btnAddUnit').click(function () {
        $.get('/MasterMaintenance/LoadUnitForm', function (html) {
            $('#divUnitConfigAdd').html(html);

            setTimeout(function () {
                $('#unitModalLabel').text('Add Unit');
                $('#UnitId').val(0);
                $('#UnitName').val('');
                $('#UnitDescription').val('');
                $('#unitModal').modal('show');
            }, 100);
        });
    });
});

// Handle Master dropdown
function onchangeddlMasterMaintenanceConfig() {
    const selectedValue = $('#ddlMasterMaintenanceConfig').val();

    $('#dvUnitConfigGrid').hide();
    $('#divTransportAdd').hide();
    $('#btnAddUnit').hide();

    if (selectedValue === "1") {
        $('#btnAddUnit').show();
        BindUnitGrid();
    } else if (selectedValue === "2") {
        $('#divTransportAdd').show();
    }
}

// Bind unit data to grid
function BindUnitGrid() {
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

            $('#tblUnitGrid tbody').html(
                count > 0 ? html : '<tr><td colspan="4" class="text-center">No records found.</td></tr>'
            );

            $('#unitTotalCount strong').text(count);
            $('#dvUnitConfigGrid').show();

            // Make rows sortable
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

            // ✅ Bind input change for sequence update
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

// Toggle active/inactive
function toggleActive(unitId, isActive) {
    const message = isActive
        ? "Are you sure you want to activate this record?"
        : "Are you sure you want to inactivate this record?";

    showConfirmation(message, function () {
        const userId = $('#loggedInUserId').val();

        $.ajax({
            url: '/MasterMaintenance/UpdateUnitStatus',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ unitId: unitId, isActive: isActive, loggedInUserId: userId }),
            success: function (res) {
                if (res.success) {
                    toastr.success(res.message);
                    BindUnitGrid();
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

// Save Unit (Add/Edit)
function saveUnit() {
    const unitName = $('#UnitName').val().trim();
    const unitDesc = $('#UnitDescription').val().trim();

    // Client-side validation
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
        }
    });
}

// Edit Unit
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

// Toggle search box visibility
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

// Hide search box on outside click
$(document).on('click', function (e) {
    const $target = $(e.target);
    const isInsideSearch = $target.closest('#unitSearchRow').length > 0;
    const isSearchIcon = $target.hasClass('bi-search');

    if (!isInsideSearch && !isSearchIcon) {
        $('#unitSearchRow').slideUp('fast');
    }
});

// Optional: filter function
function filterUnitGrid() {
    const search = $('#txtUnitSearch').val().toLowerCase();

    $('#tblUnitGrid tbody tr').each(function () {
        const unit = $(this).find('td:eq(1)').text().toLowerCase();
        const desc = $(this).find('td:eq(2)').text().toLowerCase();

        const match = unit.includes(search) || desc.includes(search);
        $(this).toggle(match);
    });
}

//Update Display order.
function updateUnitDisplayOrder(unitId, oldOrder, newOrder) {
    $.post('/MasterMaintenance/UpdateUnitDisplayOrder', {
        unitId: unitId,
        oldSeq: oldOrder,
        newSeq: newOrder
    })
        .done(function (response) {
            if (response.success) {
                toastr.success(response.message);
                BindUnitGrid(); // Reload the grid after successful update
            } else {
                toastr.error(response.message || "Failed to update unit order.");
            }
        })
        .fail(function () {
            toastr.error("Server error while updating unit order.");
        });
}


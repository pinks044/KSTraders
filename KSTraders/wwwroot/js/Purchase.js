let unitList = [];
let supplierList = [];
let transportList = [];
let paymentStatusList = [];
let handlerList = [];
const unitOptions = JSON.parse($('#unitOptionsJson').val());

$(document).ready(function () {
    loadDropdowns();
    calculateTotalAmounts();

    $('#PurchaseMaster_CGST, #PurchaseMaster_SGST, #PurchaseMaster_IGST, #PurchaseMaster_Discount, #PurchaseMaster_TransportPayment, #PurchaseMaster_OtherCharges')
        .on('input', function () {
            calculateTotalAmounts();
        });

    if ($('#tblItems tbody tr').length === 0) {
        addRow();
    }
    reindexRows();
});
$(document).on('change', 'input[type="checkbox"][name^="PurchaseDetails"][name$=".IsStockAvailable"]', function () {
    const $checkbox = $(this);
    const hiddenName = $checkbox.attr('name');

    if ($checkbox.is(':checked')) {
        $checkbox.val('true');
        // Remove previously added hidden input
        $checkbox.siblings('input[type="hidden"][name="' + hiddenName + '"]').remove();
    } else {
        $checkbox.val('true'); // still keep value 1 in checkbox
        // Add hidden input to post value 0
        if ($checkbox.siblings('input[type="hidden"][name="' + hiddenName + '"]').length === 0) {
            $checkbox.after('<input type="hidden" name="' + hiddenName + '" value="false" />');
        }
    }
});
function loadDropdowns() {
    $.ajax({
        url: '/Purchase/LoadPurchaseDropdowns', // adjust to your controller action
        type: 'GET',
        success: function (response) {
            if (response) {
                supplierList = response.supplierList || [];
                transportList = response.transportList || [];
                paymentStatusList = response.paymentStatusList || [];

                transportReceivedByList = response.transportReceivedByList || []; 
                transportPaymentByList = response.transportPaymentByList || [];
                paymentMadeByList = response.paymentMadeByList || [];

                bindDropdown('#SupplierID', supplierList);
                bindDropdown('#TransportID', transportList);
                bindDropdown('#PaymentStatusID', paymentStatusList);
                bindDropdown('#TransportReceivedByID', transportReceivedByList);
                bindDropdown('#TransportPaymentByID', transportPaymentByList);
                bindDropdown('#PaymentMadeByID', paymentMadeByList);

            }
        },
        error: function () {
            toastr.error('Failed to load dropdown data');
        }
    });
}

function bindDropdown(selector, list) {
    const $dropdown = $(selector);
    $dropdown.empty();

    $dropdown.append($('<option>').val('').text('-- Select --'));

    list.forEach(item => {
        const value = item.Value ?? item.Id;
        const text = item.Text ?? item.Name;
        $dropdown.append($('<option>').val(value).text(text));
    });

    // Assign class based on selector for SumoSelect targeting
    if (selector === '#SupplierID') $dropdown.addClass('supplier-dropdown');
    else if (selector === '#TransportID') $dropdown.addClass('transport-dropdown');
    else if (selector === '#TransportReceivedByID' || selector === '#TransportPaymentByID' || selector === '#PaymentMadeByID')
        $dropdown.addClass('handler-dropdown');
    else if (selector === '#PaymentStatusID') $dropdown.addClass('payment-status-dropdown');

    // Re-initialize SumoSelect
    $dropdown.SumoSelect({ search: true, searchText: 'Search...', placeholder: '-- Select --' });
}
function initializeDropdowns() {
    $('.supplier-dropdown').SumoSelect({ search: true, searchText: 'Search Supplier...' });
    $('.transport-dropdown').SumoSelect({ search: true, searchText: 'Search Transport...' });
    $('.handler-dropdown').SumoSelect({ search: true, searchText: 'Search Handler...' });
    $('.payment-status-dropdown').SumoSelect({ search: true, searchText: 'Search Status...' });
   
}

function buildUnitSelect(index, selectedValue) {
    let options = '<option value="">-- Select Unit --</option>';
    unitOptions.forEach(u => {
        const selected = (selectedValue != null && u.UnitID === selectedValue) ? ' selected' : '';
        options += `<option value="${u.UnitID}"${selected}>${u.Unit}</option>`;
    });
    return `<select name="PurchaseDetails[${index}].UnitId" class="form-select unit-dropdown">${options}</select>`;
}

function addRow(item = {}) {
    const index = $('#tblItems tbody tr').length;

    const row = `
        <tr>
            <td class="text-center align-middle" style="width: 10px;">
                <span class="sr-no">${index + 1}</span>
                <input type="hidden" name="PurchaseDetails[${index}].SrNo" 
                    class="sr-no-input" value="${index + 1}" />
            </td>


            <td style="width: 25%;">
                <input name="PurchaseDetails[${index}].GoodsDescription"
                       class="form-control" 
                       value="${item.GoodsDescription || ''}" required />
            </td>

            <td style="width: 100px;">
                <input name="PurchaseDetails[${index}].Quantity" 
                       class="form-control quantity text-end" 
                       type="number" min="0" step="1" 
                       value="${item.Quantity || ''}" 
                       onchange="calculateSubtotal(this)" />
            </td>

            <td style="width: 150px;"> <!-- Updated width for Unit dropdown -->
                ${buildUnitSelect(index, item.UnitId)}
            </td>

            <td style="width: 120px;">
                <input name="PurchaseDetails[${index}].UnitPrice" 
                       class="form-control unit-price text-end" 
                       type="number" step="0.01" 
                       value="${item.UnitPrice || ''}" 
                       onchange="calculateSubtotal(this)" />
            </td>

            <td style="width: 130px;">
                <input name="PurchaseDetails[${index}].Subtotal" 
                       class="form-control subtotal text-end" 
                       type="number" step="0.01" 
                       value="${item.Subtotal || ''}" readonly />
            </td>
            <td class="text-center align-middle" style="width: 80px;">
                <input type="checkbox"
                       name="PurchaseDetails[${index}].IsStockAvailable" 
                       class="form-check-input stock-checkbox" 
                       value="true" checked />
            </td>
            <td class="text-center align-middle" style="width: 60px;">
                <button type="button" 
                        class="btn btn-sm btn-danger" 
                        onclick="removeRow(this)">X</button>
            </td>
        </tr>`

    $('#tblItems tbody').append(row);
    $('#tblItems tbody tr:last .unit-dropdown').SumoSelect({
        search: true,
        searchText: 'Search Unit...'
    });
    reindexRows();
}


function removeRow(btn) {
    $(btn).closest('tr').remove();
    reindexRows();
    calculateTotalAmounts();
}

function reindexRows() {
                $('#tblItems tbody tr').each(function (i, row) {
                    // If controller provides Sr No as a property, e.g., item.SrNo
                    const srNo = $(row).data('srno') || (i + 1);
                    $(row).find('.sr-no').text(srNo);
                    $(row).find('input, select').each(function () {
                        const name = $(this).attr('name');
                        if (name) {
                            const newName = name.replace(/\[\d+\]/, `[${i}]`);
                            $(this).attr('name', newName);
                        }
                    });
                });
            }

function calculateSubtotal(elem) {
    const row = $(elem).closest('tr');
    const quantity = parseFloat(row.find('.quantity').val()) || 0;
    const unitPrice = parseFloat(row.find('.unit-price').val()) || 0;
    const subtotal = quantity * unitPrice;
    row.find('.subtotal').val(subtotal.toFixed(2));
    calculateTotalAmounts();
}

function calculateTotalAmounts() {
    let billAmount = 0;

    // Sum all item subtotals
    $('.subtotal').each(function () {
        billAmount += parseFloat($(this).val()) || 0;
    });

    // Get percentage values from input
    const cgstPercent = parseFloat($('#PurchaseMaster_CGST').val()) || 0;
    const sgstPercent = parseFloat($('#PurchaseMaster_SGST').val()) || 0;
    const igstPercent = parseFloat($('#PurchaseMaster_IGST').val()) || 0;

    const discount = parseFloat($('#PurchaseMaster_Discount').val()) || 0;
    const otherCharges = parseFloat($('#PurchaseMaster_OtherCharges').val()) || 0;
    const transportPayment = parseFloat($('#PurchaseMaster_TransportPayment').val()) || 0;

    // Calculate GST amounts
    const cgstAmount = (billAmount * cgstPercent) / 100;
    const sgstAmount = (billAmount * sgstPercent) / 100;
    const igstAmount = (billAmount * igstPercent) / 100;

    const totalAmount = billAmount + cgstAmount + sgstAmount + igstAmount - discount;
    const grandTotal = totalAmount + otherCharges + transportPayment;

    // Set computed values
    $('#PurchaseMaster_BillAmount').val(billAmount.toFixed(2));
    $('#PurchaseMaster_CGST_Amount').val(cgstAmount.toFixed(2));
    $('#PurchaseMaster_SGST_Amount').val(sgstAmount.toFixed(2));
    $('#PurchaseMaster_IGST_Amount').val(igstAmount.toFixed(2));
    $('#PurchaseMaster_TotalAmount').val(totalAmount.toFixed(2));
    $('#PurchaseMaster_GrandTotal').val(grandTotal.toFixed(2));

}


// Load unit options and model from hidden fields
const unitOptions = JSON.parse($('#unitOptionsJson').val());
const model = JSON.parse($('#modelJson').val());

$(function () {
    console.log("Loaded unit options:", unitOptions);
    console.log("Loaded model:", model);

    if (model && model.InvoiceId > 0) {
        // Edit Mode
        console.log("Edit Mode: Loading existing items...");
        if (model.InvoiceItems && model.InvoiceItems.length > 0) {
            loadExistingInvoiceItems(model.InvoiceItems);
        } else {
            addInvoiceItemRow();
        }
    } else {
        // Create Mode
        console.log("Create Mode: Adding one empty row...");
        addInvoiceItemRow();
    }
});

// Build Unit Select Dropdown for each row
function buildUnitSelect(index, selectedValue) {
    let options = '<option value="">-- Select Unit --</option>';
    unitOptions.forEach(u => {
        const selected = (selectedValue != null && u.UnitID === selectedValue) ? ' selected' : '';
        options += `<option value="${u.UnitID}"${selected}>${u.Unit}</option>`;
    });

    return `<select name="InvoiceItems[${index}].UnitId" class="form-select form-select-sm unit-select unit-sumo">
                ${options}
            </select>`;
}

function getEmptyInvoiceItem() {
    return {
        GoodsDescription: '',
        Quantity: '',
        UnitId: '',
        UnitPrice: ''
    };
}
function initUnitSumoSelects() {
    $('.unit-sumo').not('.SumoUnder').each(function () {
        $(this).SumoSelect({
            search: true,
            floatWidth: 1200,
            searchText: 'Search Unit...',
            placeholder: 'Select Unit',
            forceCustomRendering: true
        });
    });
}

function addInvoiceItemRow() {
    const index = $("#invoiceItemsTable tbody tr").length;
    const newItem = getEmptyInvoiceItem();
    const rowHtml = createInvoiceItemRow(index, newItem);
    $('#invoiceItemsTable tbody').append(rowHtml);

    initUnitSumoSelects();

    reindexInvoiceItemRows();
}
function loadExistingInvoiceItems(items) {
    $("#invoiceItemsTable tbody").empty();
    items.forEach(function (item, index) {
        const row = createInvoiceItemRow(index, item);
        $("#invoiceItemsTable tbody").append(row);
    });
    reindexInvoiceItemRows();
    recalcTotals();
}

function createInvoiceItemRow(index, item) {
    return `
        <tr>
            <td class="text-center align-middle" style="width: 50px;">
                ${index + 1}
            </td>

            <td style="width: 35%;">
                <input name="InvoiceItems[${index}].GoodsDescription" 
                       class="form-control" 
                       value="${item.GoodsDescription || ''}" />
            </td>

            <td style="width: 80px;">
                <input name="InvoiceItems[${index}].Quantity" 
                       type="number" min="1"
                       class="form-control form-control-sm qty-input text-end" 
                       value="${item.Quantity || ''}" />
            </td>

            <td style="width: 120px;">
                ${buildUnitSelect(index, item.UnitId || '')}
            </td>

            <td style="width: 120px;">
                <input name="InvoiceItems[${index}].UnitPrice" 
                       type="number" min="0" step="0.01" 
                       class="form-control form-control-sm price-input text-end" 
                       value="${item.UnitPrice || ''}" />
            </td>

            <td style="width: 130px;">
                <input type="text" readonly 
                       class="form-control form-control-sm amount-field text-end" 
                       value="${((item.Quantity || 0) * (item.UnitPrice || 0)).toFixed(2)}" />
            </td>

            <td class="text-center align-middle" style="width: 100px;">
                <button type="button" class="btn btn-sm btn-outline-success add-item-btn">
                    <i class="bi bi-plus-circle"></i>
                </button>
                <button type="button" class="btn btn-sm btn-danger remove-item-btn">
                    &times;
                </button>
            </td>
        </tr>
    `;
}




function recalcTotals() {
    let totalAmount = 0;
    $("#invoiceItemsTable tbody tr").each(function () {
        const qty = parseFloat($(this).find(".qty-input").val()) || 0;
        const price = parseFloat($(this).find(".price-input").val()) || 0;
        const amount = qty * price;
        $(this).find(".amount-field").val(amount.toFixed(2));
        totalAmount += amount;
    });

    const freight = parseFloat($("#freightChargesInput").val()) || 0;
    const cgst = parseFloat($("#cgstPercentInput").val()) || 0;
    const sgst = parseFloat($("#sgstPercentInput").val()) || 0;
    const igst = parseFloat($("#igstPercentInput").val()) || 0;

    const taxable = totalAmount + freight;
    const cgstAmt = taxable * cgst / 100;
    const sgstAmt = taxable * sgst / 100;
    const igstAmt = taxable * igst / 100;
    const grand = taxable + cgstAmt + sgstAmt + igstAmt;
    const rounded = Math.round(grand);
    const squareOff = rounded - grand;

    $("#taxableValueDisplay").text(taxable.toFixed(2));
    $("#cgstAmountDisplay").text(cgstAmt.toFixed(2));
    $("#sgstAmountDisplay").text(sgstAmt.toFixed(2));
    $("#igstAmountDisplay").text(igstAmt.toFixed(2));
    $("#grandTotalDisplay").text(rounded.toFixed(2));
    $("#squareOffAmountDisplay").text(squareOff.toFixed(2));
    $("#freightChargesDisplay").text(freight.toFixed(2));
}

$(document).on("click", ".add-item-btn", function () {
    const index = $("#invoiceItemsTable tbody tr").length;
    const newItem = getEmptyInvoiceItem();
    $(this).closest("tr").after(createInvoiceItemRow(index, newItem));
    initUnitSumoSelects();
    reindexInvoiceItemRows();
    recalcTotals();
});

$(document).on("click", ".remove-item-btn", function () {
    if (confirm("Are you sure you want to remove this item?")) {
        $(this).closest("tr").remove();
        reindexInvoiceItemRows();
        recalcTotals();
    }
});

$(document).on("keydown", ".price-input", function (e) {
    if (e.key === "Enter") {
        e.preventDefault();
        const $lastRow = $("#invoiceItemsTable tbody tr").last();
        if ($(this).closest("tr")[0] === $lastRow[0]) {
            addInvoiceItemRow();
        }
    }
});

$(document).on("input", ".qty-input, .price-input", recalcTotals);
$("#freightChargesInput, #cgstPercentInput, #sgstPercentInput, #igstPercentInput").on("input", recalcTotals);

$(document).ready(function () {
    $('#saveInvoiceBtn').on('click', function (e) {
        e.preventDefault();
        let $form = $('#invoiceForm');
        if (!$form.valid()) return;

        $('#invoiceItemsTable tbody tr').each(function () {
            const desc = $(this).find("input[name*='GoodsDescription']").val()?.trim();
            const qty = $(this).find("input[name*='Quantity']").val()?.trim();
            const price = $(this).find("input[name*='UnitPrice']").val()?.trim();
            if (!desc && !qty && !price) $(this).remove();
        });

        $(this).prop('disabled', true).text('Submitting...');
        $form.submit();
    });
});

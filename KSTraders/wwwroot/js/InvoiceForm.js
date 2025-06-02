// Declare unitOptions globally so all functions can access it
let unitOptions = [];

$(function () {
    // Parse unitOptions JSON once on page load
    const rawJsonElem = $("#unitOptionsJson");
    const rawJson = rawJsonElem.length ? rawJsonElem.val() : null;

    if (rawJson) {
        try {
            unitOptions = JSON.parse(rawJson) || [];
            console.log("Parsed unit options:", unitOptions); // DEBUG
        } catch (e) {
            console.error("Invalid JSON in #unitOptionsJson", e);
        }
    }

    // Initialize invoice items table
    if ($("#invoiceItemsTable tbody tr").length === 0) {
        addInvoiceItemRow();
    } else {
        reindexInvoiceItemRows();
        recalcTotals();
    }
});

// Build the Unit select dropdown HTML
function buildUnitSelect(index, selectedValue) {
    console.log("Building select for index:", index, "with selectedValue:", selectedValue);
    let options = '<option value="">-- Select Unit --</option>';
    unitOptions.forEach(u => {
        const selected = (selectedValue != null && u.UnitID == selectedValue) ? ' selected' : '';
        options += `<option value="${u.UnitID}"${selected}>${u.Unit}</option>`;
    });
    return `<select name="InvoiceItems[${index}].UnitID" class="form-select unit-select">${options}</select>`;
}

// Create a new invoice item row HTML
function createInvoiceItemRow(index, selectedUnitId = "") {
    return `
        <tr>
            <td class="sr-no text-center">${index + 1}</td>
            <td><input name="InvoiceItems[${index}].GoodsDescription" class="form-control" /></td>
            <td><input name="InvoiceItems[${index}].Quantity" type="number" min="1" class="form-control qty-input" /></td>
            <td>${buildUnitSelect(index, selectedUnitId)}</td>
            <td><input name="InvoiceItems[${index}].UnitPrice" type="number" min="0" step="0.01" class="form-control price-input" /></td>
            <td><input type="text" readonly class="form-control amount-field" /></td>
            <td class="text-center align-middle" style="white-space: nowrap;">
                <button type="button" class="btn btn-sm btn-outline-success add-item-btn" title="Add Row Below" style="padding: 0.25rem 0.5rem;">
                    <i class="bi bi-plus-circle"></i>
                </button>
                <button type="button" class="btn btn-sm btn-danger remove-item-btn" title="Remove Row">
                    &times;
                </button>
            </td>
        </tr>`;
}

// Add a new row at the end of the invoice items table
function addInvoiceItemRow() {
    const index = $("#invoiceItemsTable tbody tr").length;
    const row = createInvoiceItemRow(index);
    $("#invoiceItemsTable tbody").append(row);
    reindexInvoiceItemRows();
    recalcTotals();
}

// Reindex input name attributes and serial numbers
function reindexInvoiceItemRows() {
    $('#invoiceItemsTable tbody tr').each(function (i, row) {
        $(row).find('td.sr-no').text(i + 1);
        $(row).find('input, select').each(function () {
            const name = $(this).attr('name');
            if (name) {
                const updatedName = name.replace(/\[\d+\]/, `[${i}]`);
                $(this).attr('name', updatedName);
            }
        });
    });
}

// Recalculate totals and update display
function recalcTotals() {
    let totalAmount = 0;
    $("#invoiceItemsTable tbody tr").each(function () {
        const qty = parseFloat($(this).find(".qty-input").val()) || 0;
        const price = parseFloat($(this).find(".price-input").val()) || 0;
        const amount = qty * price;
        $(this).find(".amount-field").val(amount ? amount.toFixed(2) : "");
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

// Event: Add new row on page-level "Add Item" button click
$("#addItemBtn").on("click", function () {
    addInvoiceItemRow();
});

// Event: Add new row below current on row-level add button click
$(document).on("click", ".add-item-btn", function () {
    const $current = $(this).closest("tr");
    const index = $current.index() + 1;
    $current.after(createInvoiceItemRow(index));
    reindexInvoiceItemRows();
    recalcTotals();
});

// Event: Remove row on row-level remove button click with confirmation
$(document).on("click", ".remove-item-btn", function () {
    if (confirm("Are you sure you want to remove this item?")) {
        $(this).closest("tr").remove();
        reindexInvoiceItemRows();
        recalcTotals();
    }
});

// Event: Add new row on Enter key press in UnitPrice field (only if last row)
$(document).on("keydown", ".price-input", function (e) {
    if (e.key === "Enter") {
        e.preventDefault();
        const $lastRow = $("#invoiceItemsTable tbody tr").last();
        if ($(this).closest("tr")[0] === $lastRow[0]) {
            addInvoiceItemRow();
        }
    }
});

// Event: Recalculate totals on qty, price, freight, and tax input changes
$(document).on("input", ".qty-input, .price-input", recalcTotals);
$("#freightChargesInput, #cgstPercentInput, #sgstPercentInput, #igstPercentInput").on("input", recalcTotals);

// Handle form submission triggered by saveInvoiceBtn click
$(document).ready(function () {
    $('#saveInvoiceBtn').on('click', function (e) {
        e.preventDefault(); // Prevent default form submit

        let $form = $('#invoiceForm');

        if (!$form.valid()) {
            return; // If validation fails, stop here
        }

        // Remove empty invoice item rows
        $('#invoiceItemsTable tbody tr').each(function () {
            const description = $(this).find("input[name*='GoodsDescription']").val()?.trim();
            const quantity = $(this).find("input[name*='Quantity']").val()?.trim();
            const unitPrice = $(this).find("input[name*='UnitPrice']").val()?.trim();

            if (!description && !quantity && !unitPrice) {
                $(this).remove();
            }
        });

        // Disable button to avoid multiple submits
        $(this).prop('disabled', true).text('Submitting...');

        // Submit the form
        $form.submit();
    });
});

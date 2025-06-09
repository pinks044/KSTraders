$(function () {
    const $buyerName = $('#BuyerName');
    const $results = $('#buyerSearchResults');

    $buyerName.on('input', function () {
        const term = $buyerName.val().trim();

        if (term.length < 2) {
            $results.empty().hide();
            clearFields();
            return;
        }

        $.ajax({
            url: '/Invoice/SearchBuyer',
            type: 'GET',
            data: { searchTerm: term },
            success: function (buyers) {
                $results.empty();
                console.log("AJAX Result:", buyers); // ADD THIS

                if (buyers.length === 0) {
                    $results.hide();
                    return;
                }

                buyers.slice(0, 10).forEach(buyer => {
                    const item = $(`
                        <a href="#" class="list-group-item list-group-item-action">
                            ${buyer.name} (${buyer.mobileNumber})
                        </a>
                    `);

                    item.on('click', function (e) {
                        e.preventDefault();

                        // Fill selected values
                        $('#BuyerName').val(buyer.name);
                        $('#BuyerId').val(buyer.id);
                        $('#BuyerAddress').val(buyer.fullAddress);
                        $('#BuyerMobileNumber').val(buyer.mobileNumber);
                        $('#BuyerGSTNumber').val(buyer.gstNumber);

                        $results.empty().hide();
                    });

                    $results.append(item);
                });

                $results.show();
            },
            error: function () {
                $results.empty().hide();
                clearFields();
            }
        });
    });

    $(document).on('click', function (e) {
        if (!$(e.target).closest('#buyerSearchResults, #BuyerName').length) {
            $results.empty().hide();
        }
    });

    // To clear the Invoice values. Here add if require.
    function clearFields() {
        $('#BuyerId').val('');
        $('#BuyerAddress').val('');
        $('#BuyerMobileNumber').val('');
        $('#BuyerGSTNumber').val('');
    }

    $('#btnClear').on('click', function () {
        clearFields();
        addInvoiceItemRow();
        // table clear
        $('#invoiceItemsTable tbody tr').find('input').val('');
        // Call function from other JS to reindex items after clearing rows
        if (typeof reindexInvoiceItem === 'function') {
            reindexInvoiceItem();
        } else {
            console.warn('reindexInvoiceItem function not found!');
        }
        $('#BuyerName').val('');
        $('#buyerSearchResults').empty().hide();
        $('#BuyerName').focus();
    });

});

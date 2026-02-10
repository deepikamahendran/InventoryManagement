$(document).ready(function () {

    const purchaseId = $('.purchase-container').data('purchaseid');

    loadHeader();
    loadItems();

    $('#productId').change(loadPrice);
    $('#addBtn').click(addItem);
    $('#saveBtn').click(savePurchase);
    $('#cancelBtn').click(cancelPurchase);

    // ================= HEADER =================
    function loadHeader() {
        $.get('/Purchase/GetPurchaseHeader', { purchaseId }, function (r) {
            $('#grnText').text(r.grn);
            $('#dateText').text(r.date);
            $('#vendorText').text(r.vendor);
        });
    }

    // ================= PRICE =================
    function loadPrice() {
        const id = $('#productId').val();
        if (!id) {
            $('#price').val('');
            return;
        }

        $.get('/Purchase/GetProductPrice', { productId: id }, function (p) {
            $('#price').val(formatIndianNumber(p));
        });
    }

    //ADD ITEM 
    function addItem() {
        const productId = $('#productId').val();
        const qty = $('#qty').val();

        if (!productId || qty <= 0) {
            alert('Product and Quantity are mandatory');
            return;
        }

        $.post('/Purchase/AddItem', { purchaseId, productId, qty }, function () {
            $('#qty').val('');
            $('#price').val('');
            $('#productId').val('');
            loadItems();
        });
    }

    //LOAD ITEMS 
    function loadItems() {
        $.get('/Purchase/GetItems', { purchaseId }, function (res) {

            let html = '';

            res.items.forEach(i => {
                html += `
                <tr>
                    <td>${i.productName}</td>

                    <td>
                        <input type="number"
                               class="qty-input"
                               id="qty_${i.purchaseDetailId}"
                               value="${i.quantity}"
                               min="1"
                               readonly />
                    </td>

                    <td>${formatIndianNumber(i.price)}</td>
                    <td>${formatIndianNumber(i.total)}</td>

                    <td>
                        <button class="action-btn btn-edit"
                                onclick="enableEdit(${i.purchaseDetailId})">
                            Edit
                        </button>

                        <button class="action-btn btn-update"
                                style="display:none"
                                id="update_${i.purchaseDetailId}"
                                onclick="updateItem(${i.purchaseDetailId})">
                            Update
                        </button>

                        <button class="action-btn btn-delete"
                                onclick="deleteItem(${i.purchaseDetailId})">
                            Delete
                        </button>
                    </td>
                </tr>`;
            });

            $('#itemsBody').html(html);
            $('#grandTotal').text(formatIndianNumber(res.totalAmount));
        });
    }

    // ENABLE EDIT
    window.enableEdit = function (id) {
        const qtyInput = $('#qty_' + id);
        qtyInput.prop('readonly', false).focus();
        $('#update_' + id).show();
    };

                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                // UPDATE ITEM 
    window.updateItem = function (id) {
        const qty = $('#qty_' + id).val();

        if (qty <= 0) {
            alert('Quantity must be greater than 0');
            return;
        }

        $.post('/Purchase/UpdateQty', { id, qty }, function () {
            loadItems();
        });
    };

    //DELETE ITEM
    window.deleteItem = function (id) {
        if (!confirm('Delete this item?')) return;

        $.post('/Purchase/DeleteItem', { id }, function () {
            loadItems();
        });
    };

    //  SAVE PURCHASE 
    function savePurchase() {

        // check if at least one item exists
        const rowCount = $('#itemsBody tr').length;

        if (rowCount === 0) {
            alert('No items added. Please add at least one product.');
            return;
        }

        $.post('/Purchase/SavePurchase', { purchaseId }, function () {
            window.location.href = '/Purchase/PurchaseList';
        });
    }

    // CANCEL PURCHASE
    function cancelPurchase() {
        if (!confirm('Cancel this purchase?')) return;

        $.post('/Purchase/CancelPurchase', { purchaseId }, function () {
            window.location.href = '/Purchase/Create';
        });
    }

    // INDIAN NUMBER FORMAT 
    function formatIndianNumber(value) {
        return Number(value).toLocaleString('en-IN', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }
});

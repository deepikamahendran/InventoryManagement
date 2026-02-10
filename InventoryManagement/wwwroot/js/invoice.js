$(document).ready(function () {

    const purchaseId = $('.invoice-container').data('purchaseid');

    loadHeader();
    loadItems();

    function loadHeader() {
        $.get('/Purchase/GetPurchaseHeader', { purchaseId }, function (r) {
            $('#grnText').text(r.grn);
            $('#dateText').text(r.date);
            $('#vendorText').text(r.vendor);
            $('#statusText').text(r.status || 'Active');
            if (r.status === 'Cancelled') {
                $('#cancelBtn').hide();
            }

        });
    }

    $('#cancelBtn').click(function () {
        if (!confirm('Are you sure you want to cancel this purchase?')) return;

        $.post('/Purchase/CancelPurchase', { purchaseId }, function () {
            alert('Purchase cancelled');
            window.location.reload();
        });
    });

    $('#deleteBtn').click(function () {

        Swal.fire({
            title: "Are you sure?",
            text: "You won't be able to revert this!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Yes, delete it!"
        }).then((result) => {

            if (result.isConfirmed) {

                $.post('/Purchase/DeletePurchase', { purchaseId }, function () {

                    Swal.fire({
                        title: "Deleted!",
                        text: "Your file has been deleted.",
                        icon: "success"
                    }).then(() => {
                        window.location.href = '/Purchase/PurchaseList';
                    });

                });

            }
        });
    });

    function loadItems() {
        $.get('/Purchase/GetItems', { purchaseId }, function (res) {

            let html = '';

            res.items.forEach(i => {
                html += `
                <tr>
                    <td>${i.productName}</td>
                    <td class="center">${i.quantity}</td>
                    <td class="right">${formatIndian(i.price)}</td>
                    <td class="right">${formatIndian(i.total)}</td>
                </tr>`;
            });

            $('#invoiceBody').html(html);
            $('#grandTotal').text(formatIndian(res.totalAmount));
        });
    }

    function formatIndian(value) {
        return Number(value).toLocaleString('en-IN', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }
});

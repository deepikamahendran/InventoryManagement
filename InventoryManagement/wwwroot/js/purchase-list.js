// Executes when the DOM is fully loaded
// Ensures HTML elements are available before JavaScript runs
$(document).ready(function () {
    loadPurchaseList();   // Load purchase list on page load
});

// Fetches purchase list data from server using AJAX
// Updates the purchase table dynamically
function loadPurchaseList() {

    // Sends GET request to Purchase controller
    $.get('/Purchase/GetPurchaseList', function (data) {

        let html = '';    // Stores dynamically generated table rows

        // Loop through each purchase record
        data.forEach(p => {

            // Build table row for each purchase
            html += `
            <tr>
                <td>${p.grnNo}</td>
                <td>${p.date}</td>
                <td>${p.vendorName}</td>

                <!-- Displays total amount in Indian currency format -->
                <td class="right">
                    ₹ ${formatIndian(p.totalAmount)}
                </td>

                <!-- Displays purchase status badge -->
                <td>
                    ${p.status === 'Cancelled'
                    ? '<span class="badge cancelled">Cancelled</span>'
                    : '<span class="badge active">Active</span>'}
                </td>

                <!-- Action column -->
                <!-- Redirects to purchase details page -->
                <td class="center">
                    <a href="/Purchase/ViewDetails/${p.purchaseId}"
                       class="btn-view">
                        View
                    </a>
                </td>
            </tr>`;
        });

        // Injects generated HTML into table body
        $('#purchaseBody').html(html);
    });
}

// Formats numbers using Indian numbering system
// Example: 1234567 → 12,34,567.00
function formatIndian(value) {
    return Number(value).toLocaleString('en-IN', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

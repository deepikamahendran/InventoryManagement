
function Init() {
    Ready();
}

function Ready() {
    AddEvents();
}

//   Event Binding

function AddEvents() {
    RemoveEvents();

    $('#createBtn').click(function () {
        createPurchase();
    });
}

function RemoveEvents() {
    $('#createBtn').off('click');
}

//   Actions

function createPurchase() {
    const vendor = $('#vendorName').val();

    if (!vendor) {
        alert('Vendor Name required');
        return;
    }

    $.post('/Purchase/CreatePurchase', { vendorName: vendor }, function (res) {
        window.location.href = '/Purchase/Details/' + res.purchaseId;
    });
}


$(document).ready(function () {
    Init();
});


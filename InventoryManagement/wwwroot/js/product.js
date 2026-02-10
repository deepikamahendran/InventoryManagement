function Init() {
    Ready();
}

function Ready() {
    loadProducts();
    AddEvents();
}

function AddEvents() {
    RemoveEvents();

    $('#addBtn').click(function () {
        addProduct();
    });
}

function RemoveEvents() {
    $('#addBtn').off('click');
}

function loadProducts() {
    $.get('/Product/GetProducts', function (data) {
        let rows = '';

        data.forEach(p => {
            rows += `
                <tr>
                    <td>${p.productName}</td>
                    <td>₹ ${parseFloat(p.productPrice).toFixed(2)}</td>
                    <td>${p.productDescription ?? ''}</td>
                    <td>
                        <button class="btn btn-warning btn-sm me-1"
                            onclick="openEdit(
                                ${p.productId},
                                '${escapeQuotes(p.productName)}',
                                ${p.productPrice},
                                '${escapeQuotes(p.productDescription ?? '')}'
                            )">
                            Edit
                        </button>

                        <button class="btn btn-danger btn-sm"
                            onclick="deleteProduct(${p.productId})">
                            Delete
                        </button>
                    </td>
                </tr>`;
        });

        $('#productBody').html(rows);
    });
}

// ADD PRODUCT

function addProduct() {

    let name = $('#pname').val().trim();
    let price = $('#pprice').val();
    let desc = $('#pdesc').val().trim();

    let valid = true;

    // NAME
    if (name === '') {
        showError('#nameError', 'Product name is required');
        valid = false;
    } else {
        hideError('#nameError');
    }

    // PRICE
    if (price === '' || isNaN(price) || parseFloat(price) <= 0) {
        showError('#priceError', 'Enter a valid price');
        valid = false;
    } else {
        hideError('#priceError');
    }

    // DESCRIPTION
    if (desc === '') {
        showError('#descError', 'Description is required');
        valid = false;
    } else {
        hideError('#descError');
    }

    if (!valid) return;

    $.post('/Product/AddProduct', {
        ProductName: name,
        ProductPrice: parseFloat(price),
        ProductDescription: desc
    }, function () {
        clearForm();
        loadProducts();
    });
}
 
//DELETE PRODUCT

function deleteProduct(id) {
    if (!confirm("Delete this product?")) return;

    $.post('/Product/DeleteProduct', { id: id }, function () {
        loadProducts();
    });
}

  // EDIT PRODUCT

function openEdit(id, name, price, desc) {
    $('#editId').val(id);
    $('#editName').val(name);
    $('#editPrice').val(parseFloat(price).toFixed(2));
    $('#editDesc').val(desc);

    new bootstrap.Modal(
        document.getElementById('editModal')
    ).show();
}

function updateProduct() {

    let name = $('#editName').val().trim();
    let price = $('#editPrice').val();
    let desc = $('#editDesc').val().trim();

    if (name === '' || desc === '' || price === '' || parseFloat(price) <= 0) {
        alert('All fields are required');
        return;
    }

    $.post('/Product/UpdateProduct', {
        ProductId: $('#editId').val(),
        ProductName: name,
        ProductPrice: parseFloat(price),
        ProductDescription: desc
    }, function () {
        loadProducts();
        bootstrap.Modal
            .getInstance(document.getElementById('editModal'))
            .hide();
    });
}

   //HELPERS

function showError(id, msg) {
    $(id).text(msg).removeClass('d-none');
}

function hideError(id) {
    $(id).addClass('d-none');
}

function clearForm() {
    $('#pname').val('');
    $('#pprice').val('');
    $('#pdesc').val('');
}

function escapeQuotes(text) {
    return text.replace(/'/g, "\\'").replace(/"/g, "&quot;");
}

$(document).ready(function () {
    Init();
});


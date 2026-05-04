// Update cart badge
function updateCartBadge() {
    fetch('/Cart/GetCartCount')
        .then(response => response.json())
        .then(data => {
            var badge = document.getElementById('cartBadge');
            if (badge) {
                badge.textContent = data.count;
                badge.classList.add('bump');
                setTimeout(() => {
                    badge.classList.remove('bump');
                }, 300);
            }
        });
}

// Add to cart
function addToCart(productId, quantity = 1) {
    fetch(`/Cart/Add?productId=${productId}&quantity=${quantity}`)
        .then(response => response.json())
        .then(data => {
            if (data.code > 0) {
                showToast('success', data.message);
                updateCartBadge();
            } else {
                showToast('error', data.message);
            }
        })
        .catch(error => {
            console.error('Error:', error);
            showToast('error', 'Có lỗi xảy ra khi thêm sản phẩm');
        });
}

// Show toast notification
function showToast(type, message) {
    var toastContainer = document.querySelector('.toast-container') || createToastContainer();
    
    var toast = document.createElement('div');
    toast.className = `toast align-items-center text-white bg-${type === 'success' ? 'success' : 'danger'} border-0`;
    toast.setAttribute('role', 'alert');
    toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                ${message}
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>
    `;
    
    toastContainer.appendChild(toast);
    var bsToast = new bootstrap.Toast(toast);
    bsToast.show();
    
    toast.addEventListener('hidden.bs.toast', function() {
        toast.remove();
    });
}

// Create toast container if not exists
function createToastContainer() {
    var container = document.createElement('div');
    container.className = 'toast-container';
    document.body.appendChild(container);
    return container;
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    updateCartBadge();
});

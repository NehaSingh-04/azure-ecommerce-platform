// Simple toast system
function showToast(message) {
    var el = document.getElementById('app-toast');
    if (!el) return;

    el.textContent = message;
    el.classList.add('toast-show');

    setTimeout(function () {
        el.classList.remove('toast-show');
    }, 3000);
}

// Minimal toast helper: renders a Bootstrap toast in the top-right corner.
// Replaces the NToastNotify client script, which is not maintained and pulls in an old Newtonsoft.Json.
(function () {
    function host() {
        let container = document.querySelector('.toast-container');
        if (!container) {
            container = document.createElement('div');
            container.className = 'toast-container position-fixed top-0 end-0 p-3';
            document.body.appendChild(container);
        }
        return container;
    }

    function show(message, variant) {
        const wrapper = document.createElement('div');
        wrapper.className = `toast align-items-center text-bg-${variant} border-0`;
        wrapper.setAttribute('role', 'alert');
        wrapper.setAttribute('aria-live', 'assertive');
        wrapper.setAttribute('aria-atomic', 'true');
        wrapper.innerHTML = `
            <div class="d-flex">
                <div class="toast-body"></div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>`;
        wrapper.querySelector('.toast-body').textContent = message;
        host().appendChild(wrapper);
        new bootstrap.Toast(wrapper, { delay: 4000 }).show();
        wrapper.addEventListener('hidden.bs.toast', () => wrapper.remove());
    }

    window.toastr = {
        success: message => show(message, 'success'),
        error: message => show(message, 'danger'),
        warning: message => show(message, 'warning'),
        info: message => show(message, 'info')
    };

    document.addEventListener('DOMContentLoaded', () => {
        document.querySelectorAll('.toast-container .toast').forEach(element => {
            new bootstrap.Toast(element, { delay: 4000 }).show();
        });
    });
})();

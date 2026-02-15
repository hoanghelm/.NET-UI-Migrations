var Notification = (function () {
    function show(message, type) {
        var container = document.querySelector('.toast-container');
        if (!container) {
            container = document.createElement('div');
            container.className = 'toast-container';
            document.body.appendChild(container);
        }

        var bgClass = type === 'success' ? 'bg-success' : type === 'error' ? 'bg-danger' : type === 'warning' ? 'bg-warning' : 'bg-info';
        var toast = document.createElement('div');
        toast.className = 'toast show ' + bgClass + ' text-white';
        toast.setAttribute('role', 'alert');
        toast.innerHTML = '<div class="toast-body d-flex justify-content-between align-items-center">' +
            '<span>' + message + '</span>' +
            '<button type="button" class="btn-close btn-close-white ms-2" onclick="this.closest(\'.toast\').remove()"></button>' +
            '</div>';

        container.appendChild(toast);
        setTimeout(function () { if (toast.parentNode) toast.remove(); }, 5000);
    }

    function success(msg) { show(msg, 'success'); }
    function error(msg) { show(msg, 'error'); }
    function warning(msg) { show(msg, 'warning'); }
    function info(msg) { show(msg, 'info'); }

    return { success: success, error: error, warning: warning, info: info, show: show };
})();

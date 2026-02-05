var Notification = (function () {
    var _container = null;
    var _timeout = 3000;

    function init() {
        if (!_container) {
            _container = $('<div class="notification"></div>');
            $('body').append(_container);
        }
    }

    function show(message, type) {
        init();

        var alertClass = 'alert-info';
        if (type === 'success') alertClass = 'alert-success';
        else if (type === 'error') alertClass = 'alert-danger';
        else if (type === 'warning') alertClass = 'alert-warning';

        var $alert = $('<div class="alert ' + alertClass + ' alert-dismissible fade show" role="alert">' +
            message +
            '<button type="button" class="btn-close" data-bs-dismiss="alert"></button>' +
            '</div>');

        _container.append($alert);

        setTimeout(function () {
            $alert.fadeOut(300, function () {
                $(this).remove();
            });
        }, _timeout);
    }

    function success(message) {
        show(message, 'success');
    }

    function error(message) {
        show(message, 'error');
    }

    function warning(message) {
        show(message, 'warning');
    }

    function info(message) {
        show(message, 'info');
    }

    return {
        show: show,
        success: success,
        error: error,
        warning: warning,
        info: info
    };
})();

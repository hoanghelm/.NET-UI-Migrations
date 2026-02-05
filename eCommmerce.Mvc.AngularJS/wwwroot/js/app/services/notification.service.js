(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .factory('notificationService', notificationService);

    notificationService.$inject = ['$timeout'];

    function notificationService($timeout) {
        var service = {
            success: success,
            error: error,
            warning: warning,
            info: info
        };

        return service;

        function success(message) {
            showToast(message, 'success');
        }

        function error(message) {
            showToast(message, 'danger');
        }

        function warning(message) {
            showToast(message, 'warning');
        }

        function info(message) {
            showToast(message, 'info');
        }

        function showToast(message, type) {
            var container = document.getElementById('toast-container');
            if (!container) {
                container = document.createElement('div');
                container.id = 'toast-container';
                document.body.appendChild(container);
            }

            var toast = document.createElement('div');
            toast.className = 'toast-notification toast-' + type;
            toast.innerHTML = '<span class="toast-message">' + escapeHtml(message) + '</span>' +
                              '<button class="toast-close">&times;</button>';

            container.appendChild(toast);

            var closeBtn = toast.querySelector('.toast-close');
            closeBtn.addEventListener('click', function() {
                removeToast(toast);
            });

            $timeout(function() {
                toast.classList.add('show');
            }, 10);

            $timeout(function() {
                removeToast(toast);
            }, 5000);
        }

        function removeToast(toast) {
            toast.classList.remove('show');
            $timeout(function() {
                if (toast.parentNode) {
                    toast.parentNode.removeChild(toast);
                }
            }, 300);
        }

        function escapeHtml(text) {
            var div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }
    }
})();

(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .directive('confirmDelete', confirmDelete);

    function confirmDelete() {
        var directive = {
            restrict: 'E',
            scope: {
                onConfirm: '&',
                itemName: '='
            },
            template: '<button type="button" class="btn btn-sm btn-danger" ng-click="showModal()">Delete</button>',
            link: link
        };

        return directive;

        function link(scope, element) {
            var modal = null;
            var modalElement = null;

            scope.showModal = function() {
                if (!modalElement) {
                    modalElement = createModal();
                    document.body.appendChild(modalElement);
                    modal = new bootstrap.Modal(modalElement);
                }

                var nameSpan = modalElement.querySelector('.delete-item-name');
                nameSpan.textContent = scope.itemName || 'this item';

                modal.show();
            };

            function createModal() {
                var div = document.createElement('div');
                div.className = 'modal fade';
                div.tabIndex = -1;
                div.innerHTML =
                    '<div class="modal-dialog">' +
                    '  <div class="modal-content">' +
                    '    <div class="modal-header">' +
                    '      <h5 class="modal-title">Confirm Delete</h5>' +
                    '      <button type="button" class="btn-close" data-bs-dismiss="modal"></button>' +
                    '    </div>' +
                    '    <div class="modal-body">' +
                    '      Are you sure you want to delete <strong class="delete-item-name"></strong>?' +
                    '    </div>' +
                    '    <div class="modal-footer">' +
                    '      <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>' +
                    '      <button type="button" class="btn btn-danger confirm-btn">Delete</button>' +
                    '    </div>' +
                    '  </div>' +
                    '</div>';

                var confirmBtn = div.querySelector('.confirm-btn');
                confirmBtn.addEventListener('click', function() {
                    modal.hide();
                    scope.$apply(function() {
                        scope.onConfirm();
                    });
                });

                return div;
            }

            scope.$on('$destroy', function() {
                if (modalElement && modalElement.parentNode) {
                    modalElement.parentNode.removeChild(modalElement);
                }
            });
        }
    }
})();

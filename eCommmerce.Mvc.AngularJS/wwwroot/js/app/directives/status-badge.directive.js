(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .directive('statusBadge', statusBadge);

    function statusBadge() {
        var directive = {
            restrict: 'E',
            scope: {
                isActive: '='
            },
            template: '<span class="status-badge" ng-class="{ \'active\': isActive, \'inactive\': !isActive }">' +
                      '{{ isActive ? "Active" : "Inactive" }}</span>'
        };

        return directive;
    }
})();

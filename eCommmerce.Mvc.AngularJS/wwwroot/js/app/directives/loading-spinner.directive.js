(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .directive('loadingSpinner', loadingSpinner);

    function loadingSpinner() {
        var directive = {
            restrict: 'E',
            template: '<div class="loading-spinner">' +
                      '  <div class="spinner"></div>' +
                      '  <span>Loading...</span>' +
                      '</div>'
        };

        return directive;
    }
})();

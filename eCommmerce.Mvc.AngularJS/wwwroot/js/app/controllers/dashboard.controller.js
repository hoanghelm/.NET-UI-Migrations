(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .controller('DashboardController', DashboardController);

    DashboardController.$inject = ['productRepository', 'notificationService'];

    function DashboardController(productRepository, notificationService) {
        var vm = this;

        vm.stats = {
            totalProducts: '-',
            activeProducts: '-',
            lowStockProducts: '-',
            categories: '-'
        };

        activate();

        function activate() {
            loadStats();
        }

        function loadStats() {
            productRepository.getDashboardStats()
                .then(function(response) {
                    if (response && response.success) {
                        vm.stats.totalProducts = response.totalProducts || 0;
                        vm.stats.activeProducts = response.activeProducts || 0;
                        vm.stats.lowStockProducts = response.lowStockProducts || 0;
                        vm.stats.categories = response.categories || 0;
                    }
                })
                .catch(function(error) {
                    notificationService.error('Failed to load dashboard statistics');
                });
        }
    }
})();

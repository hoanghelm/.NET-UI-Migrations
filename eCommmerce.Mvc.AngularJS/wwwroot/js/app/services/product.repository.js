(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .factory('productRepository', productRepository);

    productRepository.$inject = ['apiService'];

    function productRepository(apiService) {
        var baseUrl = '/Product';

        var service = {
            getAll: getAll,
            getById: getById,
            getCategories: getCategories,
            create: create,
            update: update,
            remove: remove,
            getDashboardStats: getDashboardStats
        };

        return service;

        function getAll(filter) {
            return apiService.get(baseUrl + '/GetProducts', filter);
        }

        function getById(id) {
            return apiService.get(baseUrl + '/GetProduct', { id: id });
        }

        function getCategories() {
            return apiService.get(baseUrl + '/GetCategories');
        }

        function create(product) {
            return apiService.post(baseUrl + '/Create', product);
        }

        function update(product) {
            return apiService.put(baseUrl + '/Update', {
                id: product.id,
                name: product.name,
                description: product.description,
                sku: product.sku,
                price: product.price,
                stockQuantity: product.stockQuantity,
                category: product.category,
                isActive: product.isActive
            });
        }

        function remove(id) {
            return apiService.remove(baseUrl + '/Delete?id=' + id);
        }

        function getDashboardStats() {
            return apiService.get('/Home/GetDashboardStats');
        }
    }
})();

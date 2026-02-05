(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .controller('ProductFormController', ProductFormController);

    ProductFormController.$inject = ['$window', 'productRepository', 'notificationService'];

    function ProductFormController($window, productRepository, notificationService) {
        var vm = this;

        vm.product = {
            name: '',
            description: '',
            sku: '',
            price: 0,
            stockQuantity: 0,
            category: '',
            isActive: true
        };

        vm.categories = [];
        vm.isEdit = false;
        vm.saving = false;

        vm.initFromPageData = initFromPageData;
        vm.save = save;

        function initFromPageData() {
            var pageData = $window.pageData || {};
            vm.categories = pageData.categories || [];

            if (pageData.product && pageData.product.id) {
                vm.isEdit = true;
                vm.product = {
                    id: pageData.product.id,
                    name: pageData.product.name || '',
                    description: pageData.product.description || '',
                    sku: pageData.product.sku || '',
                    price: pageData.product.price || 0,
                    stockQuantity: pageData.product.stockQuantity || 0,
                    category: pageData.product.category || '',
                    isActive: pageData.product.isActive !== false
                };
            }
        }

        function save(form) {
            if (form.$invalid) {
                angular.forEach(form.$error, function(controls) {
                    angular.forEach(controls, function(control) {
                        control.$setTouched();
                    });
                });
                return;
            }

            vm.saving = true;

            var promise = vm.isEdit
                ? productRepository.update(vm.product)
                : productRepository.create(vm.product);

            promise
                .then(function(response) {
                    if (response && response.success) {
                        notificationService.success(vm.isEdit ? 'Product updated successfully' : 'Product created successfully');
                        $window.location.href = '/Product';
                    } else {
                        notificationService.error('Failed to save product');
                    }
                })
                .catch(function(error) {
                    notificationService.error(error || 'Failed to save product');
                })
                .finally(function() {
                    vm.saving = false;
                });
        }
    }
})();

(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .controller('ProductListController', ProductListController);

    ProductListController.$inject = ['$window', 'productRepository', 'notificationService'];

    function ProductListController($window, productRepository, notificationService) {
        var vm = this;

        vm.products = [];
        vm.filteredProducts = [];
        vm.displayedProducts = [];
        vm.categories = [];
        vm.loading = false;

        vm.filter = {
            searchTerm: '',
            category: '',
            minPrice: null,
            maxPrice: null,
            isActive: ''
        };

        vm.sortColumn = 'name';
        vm.sortDirection = 'asc';

        vm.currentPage = 1;
        vm.pageSize = 10;
        vm.totalPages = 1;
        vm.pages = [];
        vm.startIndex = 0;
        vm.endIndex = 0;

        vm.initFromPageData = initFromPageData;
        vm.loadProducts = loadProducts;
        vm.sortBy = sortBy;
        vm.goToPage = goToPage;
        vm.deleteProduct = deleteProduct;
        vm.onSearchKeyPress = onSearchKeyPress;

        function initFromPageData() {
            var pageData = $window.pageData || {};
            vm.categories = pageData.categories || [];
            loadProducts();
        }

        function loadProducts() {
            vm.loading = true;

            var params = {
                searchTerm: vm.filter.searchTerm || null,
                category: vm.filter.category || null,
                minPrice: vm.filter.minPrice || null,
                maxPrice: vm.filter.maxPrice || null,
                isActive: vm.filter.isActive === '' ? null : vm.filter.isActive,
                pageNumber: 1,
                pageSize: 1000
            };

            productRepository.getAll(params)
                .then(function(response) {
                    if (response && response.success) {
                        vm.products = response.data || [];
                        applyClientSideFiltering();
                    }
                })
                .catch(function() {
                    notificationService.error('Failed to load products');
                })
                .finally(function() {
                    vm.loading = false;
                });
        }

        function applyClientSideFiltering() {
            vm.filteredProducts = vm.products.slice();
            applySorting();
            calculatePagination();
            updateDisplayedProducts();
        }

        function applySorting() {
            var column = vm.sortColumn;
            var direction = vm.sortDirection === 'asc' ? 1 : -1;

            vm.filteredProducts.sort(function(a, b) {
                var valA = a[column];
                var valB = b[column];

                if (valA === null || valA === undefined) valA = '';
                if (valB === null || valB === undefined) valB = '';

                if (typeof valA === 'string') valA = valA.toLowerCase();
                if (typeof valB === 'string') valB = valB.toLowerCase();

                if (valA < valB) return -1 * direction;
                if (valA > valB) return 1 * direction;
                return 0;
            });
        }

        function sortBy(column) {
            if (vm.sortColumn === column) {
                vm.sortDirection = vm.sortDirection === 'asc' ? 'desc' : 'asc';
            } else {
                vm.sortColumn = column;
                vm.sortDirection = 'asc';
            }
            applyClientSideFiltering();
        }

        function calculatePagination() {
            vm.totalPages = Math.ceil(vm.filteredProducts.length / vm.pageSize) || 1;
            if (vm.currentPage > vm.totalPages) {
                vm.currentPage = vm.totalPages;
            }

            vm.pages = [];
            var startPage = Math.max(1, vm.currentPage - 2);
            var endPage = Math.min(vm.totalPages, vm.currentPage + 2);

            for (var i = startPage; i <= endPage; i++) {
                vm.pages.push(i);
            }
        }

        function updateDisplayedProducts() {
            vm.startIndex = (vm.currentPage - 1) * vm.pageSize;
            vm.endIndex = Math.min(vm.startIndex + vm.pageSize, vm.filteredProducts.length);
            vm.displayedProducts = vm.filteredProducts.slice(vm.startIndex, vm.endIndex);
        }

        function goToPage(page) {
            if (page < 1 || page > vm.totalPages) return;
            vm.currentPage = page;
            calculatePagination();
            updateDisplayedProducts();
        }

        function deleteProduct(product) {
            productRepository.remove(product.id)
                .then(function(response) {
                    if (response && response.success) {
                        notificationService.success('Product deleted successfully');
                        loadProducts();
                    } else {
                        notificationService.error('Failed to delete product');
                    }
                })
                .catch(function(error) {
                    notificationService.error(error || 'Failed to delete product');
                });
        }

        function onSearchKeyPress(event) {
            if (event.keyCode === 13) {
                event.preventDefault();
                loadProducts();
            }
        }
    }
})();

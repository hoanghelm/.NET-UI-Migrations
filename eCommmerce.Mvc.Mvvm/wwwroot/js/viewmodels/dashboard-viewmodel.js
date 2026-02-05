var DashboardViewModel = (function () {
    var _elements = {
        totalProducts: null,
        activeProducts: null,
        lowStockProducts: null,
        categories: null
    };

    function init() {
        initializeElements();
        loadDashboardStats();
    }

    function initializeElements() {
        _elements.totalProducts = $('#totalProducts');
        _elements.activeProducts = $('#activeProducts');
        _elements.lowStockProducts = $('#lowStockProducts');
        _elements.categories = $('#categories');
    }

    function loadDashboardStats() {
        ApiConfig.get('/Home/GetDashboardStats')
            .done(function (response) {
                if (response && response.success) {
                    updateStats(response);
                }
            })
            .fail(function () {
                Notification.error('Failed to load dashboard statistics');
            });
    }

    function updateStats(data) {
        if (_elements.totalProducts) {
            _elements.totalProducts.text(data.totalProducts || 0);
        }
        if (_elements.activeProducts) {
            _elements.activeProducts.text(data.activeProducts || 0);
        }
        if (_elements.lowStockProducts) {
            _elements.lowStockProducts.text(data.lowStockProducts || 0);
        }
        if (_elements.categories) {
            _elements.categories.text(data.categories || 0);
        }
    }

    return {
        init: init
    };
})();

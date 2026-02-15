var DashboardService = (function () {
    function getStats() { return ApiConfig.get('/api/reports/dashboard'); }

    return { getStats: getStats };
})();

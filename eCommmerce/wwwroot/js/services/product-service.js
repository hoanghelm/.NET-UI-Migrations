var ProductService = (function () {
    function getAll(params) {
        var query = Object.keys(params || {}).filter(function(k) { return params[k] !== null && params[k] !== undefined && params[k] !== ''; }).map(function (k) { return k + '=' + encodeURIComponent(params[k]); }).join('&');
        return ApiConfig.get('/api/products' + (query ? '?' + query : ''));
    }
    function getById(id) { return ApiConfig.get('/api/products/' + id); }
    function create(data) { return ApiConfig.post('/api/products', data); }
    function update(id, data) { return ApiConfig.put('/api/products/' + id, data); }
    function remove(id) { return ApiConfig.del('/api/products/' + id); }

    return { getAll: getAll, getById: getById, create: create, update: update, remove: remove };
})();

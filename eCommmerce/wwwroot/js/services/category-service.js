var CategoryService = (function () {
    function getAll() { return ApiConfig.get('/api/categories'); }
    function getById(id) { return ApiConfig.get('/api/categories/' + id); }
    function create(data) { return ApiConfig.post('/api/categories', data); }
    function update(id, data) { return ApiConfig.put('/api/categories/' + id, data); }
    function remove(id) { return ApiConfig.del('/api/categories/' + id); }

    return { getAll: getAll, getById: getById, create: create, update: update, remove: remove };
})();

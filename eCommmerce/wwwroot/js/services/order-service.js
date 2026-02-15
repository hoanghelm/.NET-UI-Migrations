var OrderService = (function () {
    function getMyOrders() { return ApiConfig.get('/api/orders/my'); }
    function getById(id) { return ApiConfig.get('/api/orders/' + id); }
    function createFromCart(notes) { return ApiConfig.post('/api/orders', { notes: notes }); }
    function getPending() { return ApiConfig.get('/api/orders/pending'); }
    function getVerified() { return ApiConfig.get('/api/orders/verified'); }
    function getAll() { return ApiConfig.get('/api/orders'); }
    function verify(id, notes) { return ApiConfig.post('/api/orders/' + id + '/verify', { notes: notes }); }
    function approve(id, notes) { return ApiConfig.post('/api/orders/' + id + '/approve', { notes: notes }); }
    function reject(id, notes) { return ApiConfig.post('/api/orders/' + id + '/reject', { notes: notes }); }

    return { getMyOrders: getMyOrders, getById: getById, createFromCart: createFromCart, getPending: getPending, getVerified: getVerified, getAll: getAll, verify: verify, approve: approve, reject: reject };
})();

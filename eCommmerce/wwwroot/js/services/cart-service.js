var CartService = (function () {
    function getCart() { return ApiConfig.get('/api/cart'); }
    function addItem(productId, quantity) { return ApiConfig.post('/api/cart/items', { productId: productId, quantity: quantity }); }
    function updateItem(cartItemId, quantity) { return ApiConfig.put('/api/cart/items', { cartItemId: cartItemId, quantity: quantity }); }
    function removeItem(cartItemId) { return ApiConfig.del('/api/cart/items/' + cartItemId); }
    function clearCart() { return ApiConfig.del('/api/cart'); }

    return { getCart: getCart, addItem: addItem, updateItem: updateItem, removeItem: removeItem, clearCart: clearCart };
})();

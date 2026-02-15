var ApiConfig = (function () {
    var baseUrl = '';

    function request(method, url, data) {
        var options = {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            credentials: 'same-origin'
        };
        if (data && method !== 'GET') {
            options.body = JSON.stringify(data);
        }
        return fetch(baseUrl + url, options)
            .then(function (response) {
                if (response.status === 401) {
                    window.location.href = '/storefront/auth/login';
                    return Promise.reject('Unauthorized');
                }
                if (response.status === 429) {
                    Notification.error('Too many requests. Please wait.');
                    return Promise.reject('Rate limited');
                }
                return response.json();
            });
    }

    function get(url) { return request('GET', url); }
    function post(url, data) { return request('POST', url, data); }
    function put(url, data) { return request('PUT', url, data); }
    function del(url) { return request('DELETE', url); }

    return { get: get, post: post, put: put, del: del };
})();

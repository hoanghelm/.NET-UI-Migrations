[← Previous: Topic 26](./26-swagger-openapi.md) | [Back to Index](./README.md) | [Next: Topic 28 →](./28-static-files-optimization.md)

# Topics 27: Frontend JavaScript Architecture

Our backend has a clean service layer pattern. We do the same thing on the frontend. Instead of scattering `fetch()` calls across every view, we have a central API config module and per-resource service modules.

## The Fetch Wrapper

See: `../wwwroot/js/api-config.js`

```javascript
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
```

This single module handles:
- **Auth redirects** -- 401 sends the user to login
- **Rate limit detection** -- 429 shows a toast notification
- **Credentials** -- `same-origin` sends cookies automatically
- **JSON serialization** -- all requests send/receive JSON

Every API call in the app goes through this. One place to change if the auth flow changes.

## Service Modules

Each resource gets its own service file. Here is the product service:

See: `../wwwroot/js/services/product-service.js`

```javascript
var ProductService = (function () {
    function getAll(params) {
        var query = Object.keys(params || {})
            .filter(function(k) { return params[k] !== null && params[k] !== undefined && params[k] !== ''; })
            .map(function (k) { return k + '=' + encodeURIComponent(params[k]); })
            .join('&');
        return ApiConfig.get('/api/products' + (query ? '?' + query : ''));
    }
    function getById(id) { return ApiConfig.get('/api/products/' + id); }
    function create(data) { return ApiConfig.post('/api/products', data); }
    function update(id, data) { return ApiConfig.put('/api/products/' + id, data); }
    function remove(id) { return ApiConfig.del('/api/products/' + id); }

    return { getAll: getAll, getById: getById, create: create, update: update, remove: remove };
})();
```

The pattern is the same for all services (`cart-service.js`, `order-service.js`, `category-service.js`, `dashboard-service.js`). Each one wraps `ApiConfig` calls and builds the URL for its resource.

## The Notification System

See: `../wwwroot/js/notification.js`

```javascript
var Notification = (function () {
    function show(message, type) {
        var container = document.querySelector('.toast-container');
        if (!container) {
            container = document.createElement('div');
            container.className = 'toast-container';
            document.body.appendChild(container);
        }
        var bgClass = type === 'success' ? 'bg-success' : type === 'error' ? 'bg-danger' : 'bg-info';
        var toast = document.createElement('div');
        toast.className = 'toast show ' + bgClass + ' text-white';
        // ... creates Bootstrap toast HTML
        container.appendChild(toast);
        setTimeout(function () { if (toast.parentNode) toast.remove(); }, 5000);
    }

    function success(msg) { show(msg, 'success'); }
    function error(msg) { show(msg, 'error'); }
    function warning(msg) { show(msg, 'warning'); }
    function info(msg) { show(msg, 'info'); }

    return { success: success, error: error, warning: warning, info: info, show: show };
})();
```

Toast notifications auto-dismiss after 5 seconds. They are used everywhere -- after adding to cart, submitting orders, handling errors.

## How Views Use Services

A typical view script looks like this:

```javascript
ProductService.getAll({ page: 1, categoryId: selectedCategory })
    .then(function(response) {
        if (response.success) {
            renderProducts(response.data);
        } else {
            Notification.error(response.errors[0]);
        }
    });
```

The view does not know about `fetch()`, URLs, or error codes. It just calls the service and handles the result.

## Why This Structure

- **Separation** -- views handle rendering, services handle data, ApiConfig handles HTTP
- **Reusability** -- multiple views can use the same service
- **Consistency** -- auth handling and error detection happen in one place
- **Testability** -- you could swap `ApiConfig` with a mock for testing

The file structure under `wwwroot/js/`:
```
js/
  api-config.js          <- fetch wrapper
  notification.js        <- toast notifications
  services/
    product-service.js   <- product API calls
    cart-service.js      <- cart API calls
    order-service.js     <- order API calls
    category-service.js  <- category API calls
    dashboard-service.js <- dashboard/report calls
```

---

[← Previous: Topic 26](./26-swagger-openapi.md) | [Back to Index](./README.md) | [Next: Topic 28 →](./28-static-files-optimization.md)

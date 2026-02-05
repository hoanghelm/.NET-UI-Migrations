var ApiConfig = (function () {
    function ajax(options) {
        var defaults = {
            type: 'GET',
            dataType: 'json',
            contentType: 'application/json'
        };

        var settings = $.extend({}, defaults, options);

        if (settings.type === 'POST' && settings.contentType === 'application/json' && typeof settings.data === 'object') {
            settings.data = JSON.stringify(settings.data);
        }

        return $.ajax(settings);
    }

    function get(url, data) {
        return ajax({
            url: url,
            type: 'GET',
            data: data
        });
    }

    function post(url, data) {
        return ajax({
            url: url,
            type: 'POST',
            data: data
        });
    }

    return {
        ajax: ajax,
        get: get,
        post: post
    };
})();

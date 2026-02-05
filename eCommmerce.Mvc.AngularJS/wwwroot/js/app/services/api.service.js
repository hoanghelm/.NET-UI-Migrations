(function() {
    'use strict';

    angular
        .module('eCommerceApp')
        .factory('apiService', apiService);

    apiService.$inject = ['$http', '$q'];

    function apiService($http, $q) {
        var service = {
            get: get,
            post: post,
            put: put,
            remove: remove
        };

        return service;

        function get(url, params) {
            var deferred = $q.defer();

            $http({
                method: 'GET',
                url: url,
                params: params
            }).then(function(response) {
                deferred.resolve(response.data);
            }).catch(function(error) {
                deferred.reject(extractError(error));
            });

            return deferred.promise;
        }

        function post(url, data) {
            var deferred = $q.defer();

            $http({
                method: 'POST',
                url: url,
                data: data,
                headers: { 'Content-Type': 'application/json' }
            }).then(function(response) {
                deferred.resolve(response.data);
            }).catch(function(error) {
                deferred.reject(extractError(error));
            });

            return deferred.promise;
        }

        function put(url, data) {
            var deferred = $q.defer();

            $http({
                method: 'PUT',
                url: url,
                data: data,
                headers: { 'Content-Type': 'application/json' }
            }).then(function(response) {
                deferred.resolve(response.data);
            }).catch(function(error) {
                deferred.reject(extractError(error));
            });

            return deferred.promise;
        }

        function remove(url) {
            var deferred = $q.defer();

            $http({
                method: 'DELETE',
                url: url
            }).then(function(response) {
                deferred.resolve(response.data);
            }).catch(function(error) {
                deferred.reject(extractError(error));
            });

            return deferred.promise;
        }

        function extractError(error) {
            if (error.data && error.data.errors) {
                return error.data.errors.join(', ');
            }
            if (error.data && error.data.message) {
                return error.data.message;
            }
            return 'An unexpected error occurred';
        }
    }
})();

(function (app, angular) {

    if (!angular) {
        return;
    }

    app.ng = app.ng || {};

    app.ng.http = {
        defaultError: {
            message: 'An error has occurred!',
            details: 'Error detail not sent by server.'
        },

        defaultError401: {
            message: 'You are not authenticated!',
            details: 'You should be authenticated (sign in) in order to perform this operation.'
        },

        defaultError403: {
            message: 'You are not authorized!',
            details: 'You are not allowed to perform this operation.'
        },

        defaultError404: {
            message: 'Resource not found!',
            details: 'The resource requested could not be found on the server.'
        },

        logError: function (error) {
            app.log.error(error);
        },

        showError: function (error) {
            if (error.details) {
                return app.message.error(error.details, error.message || app.ng.http.defaultError.message);
            } else {
                return app.message.error(error.message || app.ng.http.defaultError.message);
            }
        },

        handleTargetUrl: function (targetUrl) {
            if (!targetUrl) {
                location.href = app.appPath;
            } else {
                location.href = targetUrl;
            }
        },

        handleNonAppErrorResponse: function (response, defer) {
            if (response.config.appHandleError !== false) {
                switch (response.status) {
                    case 401:
                        app.ng.http.handleUnAuthorizedRequest(
                            app.ng.http.showError(app.ng.http.defaultError401),
                            app.appPath
                        );
                        break;
                    case 403:
                        app.ng.http.showError(app.ajax.defaultError403);
                        break;
                    case 404:
                        app.ng.http.showError(app.ajax.defaultError404);
                        break;
                    default:
                        app.ng.http.showError(app.ng.http.defaultError);
                        break;
                }
            }

            defer.reject(response);
        },

        handleUnAuthorizedRequest: function (messagePromise, targetUrl) {
            if (messagePromise) {
                messagePromise.done(function () {
                    app.ng.http.handleTargetUrl(targetUrl || app.appPath);
                });
            } else {
                app.ng.http.handleTargetUrl(targetUrl || app.appPath);
            }
        },

        handleResponse: function (response, defer) {
            var originalData = response.data;

            if (originalData.success === true) {
                response.data = originalData.result;
                defer.resolve(response);

                if (originalData.targetUrl) {
                    app.ng.http.handleTargetUrl(originalData.targetUrl);
                }
            } else if (originalData.success === false) {
                var messagePromise = null;

                if (originalData.error) {
                    if (response.config.appHandleError !== false) {
                        messagePromise = app.ng.http.showError(originalData.error);
                    }
                } else {
                    originalData.error = defaultError;
                }

                app.ng.http.logError(originalData.error);

                response.data = originalData.error;
                defer.reject(response);

                if (response.status == 401 && response.config.appHandleError !== false) {
                    app.ng.http.handleUnAuthorizedRequest(messagePromise, originalData.targetUrl);
                }
            } else { //not wrapped result
                defer.resolve(response);
            }
        }
    }

    var appModule = angular.module('app', []);

    appModule.config([
        '$httpProvider', function ($httpProvider) {
            $httpProvider.interceptors.push(['$q', function ($q) {

                return {

                    'request': function (config) {
                        if (config.url.indexOf('.cshtml') !== -1) {
                            config.url = app.appPath + 'AppAppView/Load?viewUrl=' + config.url + '&_t=' + app.pageLoadTime.getTime();
                        }

                        return config;
                    },

                    'response': function (response) {
                        if (!response.data || !response.data.__app) {
                            //Non APP related return value
                            return response;
                        }

                        var defer = $q.defer();
                        app.ng.http.handleResponse(response, defer);
                        return defer.promise;
                    },

                    'responseError': function (ngError) {
                        var defer = $q.defer();

                        if (!ngError.data || !ngError.data.__app) {
                            app.ng.http.handleNonAppErrorResponse(ngError, defer);
                        } else {
                            app.ng.http.handleResponse(ngError, defer);
                        }

                        return defer.promise;
                    }

                };
            }]);
        }
    ]);

    app.event.on('app.dynamicScriptsInitialized', function () {
        app.ng.http.defaultError.message = app.localization.appWeb('DefaultError');
        app.ng.http.defaultError.details = app.localization.appWeb('DefaultErrorDetail');
        app.ng.http.defaultError401.message = app.localization.appWeb('DefaultError401');
        app.ng.http.defaultError401.details = app.localization.appWeb('DefaultErrorDetail401');
        app.ng.http.defaultError403.message = app.localization.appWeb('DefaultError403');
        app.ng.http.defaultError403.details = app.localization.appWeb('DefaultErrorDetail403');
        app.ng.http.defaultError404.message = app.localization.appWeb('DefaultError404');
        app.ng.http.defaultError404.details = app.localization.appWeb('DefaultErrorDetail404');
    });

})((app || (app = {})), (angular || undefined));
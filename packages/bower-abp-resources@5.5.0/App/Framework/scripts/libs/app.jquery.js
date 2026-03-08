(function (define) {
  define(['jquery', 'app-web-resources'], function ($, app) {
    return (function () {

      if (!$) {
        return;
      }

      if (!app) {
        return;
      }

      /* JQUERY ENHANCEMENTS ***************************************************/

      // app.ajax -> uses $.ajax ------------------------------------------------

      app.ajax = function (userOptions) {
        userOptions = userOptions || {};

        var options = $.extend(true, {}, app.ajax.defaultOpts, userOptions);
        var oldBeforeSendOption = options.beforeSend;
        options.beforeSend = function (xhr, settings) {
          if (oldBeforeSendOption) {
            oldBeforeSendOption(xhr, settings);
          }

          xhr.setRequestHeader("Pragma", "no-cache");
          xhr.setRequestHeader("Cache-Control", "no-cache");
          xhr.setRequestHeader("Expires", "Sat, 01 Jan 2000 00:00:00 GMT");
        };

        options.success = undefined;
        options.error = undefined;

        return $.Deferred(function ($dfd) {
          $.ajax(options)
            .done(function (data, textStatus, jqXHR) {
              if (data.__app) {
                app.ajax.handleResponse(data, userOptions, $dfd, jqXHR);
              } else {
                $dfd.resolve(data);
                userOptions.success && userOptions.success(data);
              }
            }).fail(function (jqXHR) {
              if (jqXHR.responseJSON && jqXHR.responseJSON.__app) {
                app.ajax.handleResponse(jqXHR.responseJSON, userOptions, $dfd, jqXHR);
              } else {
                app.ajax.handleNonAppErrorResponse(jqXHR, userOptions, $dfd);
              }
            });
        });
      };

      $.extend(app.ajax, {
        defaultOpts: {
          dataType: 'json',
          type: 'POST',
          contentType: 'application/json',
          headers: {
            'X-Requested-With': 'XMLHttpRequest'
          }
        },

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
          details: 'The resource requested could not found on the server.'
        },

        logError: function (error) {
          app.log.error(error);
        },

        showError: function (error) {
          if (error.details) {
            return app.message.error(error.details, error.message);
          } else {
            return app.message.error(error.message || app.ajax.defaultError.message);
          }
        },

        handleTargetUrl: function (targetUrl) {
          if (!targetUrl) {
            location.href = app.appPath;
          } else {
            location.href = targetUrl;
          }
        },

        handleNonAppErrorResponse: function (jqXHR, userOptions, $dfd) {
          if (userOptions.appHandleError !== false) {
            switch (jqXHR.status) {
              case 401:
                app.ajax.handleUnAuthorizedRequest(
                  app.ajax.showError(app.ajax.defaultError401),
                  app.appPath
                );
                break;
              case 403:
                app.ajax.showError(app.ajax.defaultError403);
                break;
              case 404:
                app.ajax.showError(app.ajax.defaultError404);
                break;
              default:
                app.ajax.showError(app.ajax.defaultError);
                break;
            }
          }

          $dfd.reject.apply(this, arguments);
          userOptions.error && userOptions.error.apply(this, arguments);
        },

        handleUnAuthorizedRequest: function (messagePromise, targetUrl) {
          if (messagePromise) {
            messagePromise.done(function () {
              app.ajax.handleTargetUrl(targetUrl);
            });
          } else {
            app.ajax.handleTargetUrl(targetUrl);
          }
        },

        handleResponse: function (data, userOptions, $dfd, jqXHR) {
          if (data) {
            if (data.success === true) {
              $dfd && $dfd.resolve(data.result, data, jqXHR);
              userOptions.success && userOptions.success(data.result, data, jqXHR);

              if (data.targetUrl) {
                app.ajax.handleTargetUrl(data.targetUrl);
              }
            } else if (data.success === false) {
              var messagePromise = null;

              if (data.error) {
                if (userOptions.appHandleError !== false) {
                  messagePromise = app.ajax.showError(data.error);
                }
              } else {
                data.error = app.ajax.defaultError;
              }

              app.ajax.logError(data.error);

              $dfd && $dfd.reject(data.error, jqXHR);
              userOptions.error && userOptions.error(data.error, jqXHR);

              if (jqXHR.status === 401 && userOptions.appHandleError !== false) {
                app.ajax.handleUnAuthorizedRequest(messagePromise, data.targetUrl);
              }
            } else { //not wrapped result
              $dfd && $dfd.resolve(data, null, jqXHR);
              userOptions.success && userOptions.success(data, null, jqXHR);
            }
          } else { //no data sent to back
            $dfd && $dfd.resolve(jqXHR);
            userOptions.success && userOptions.success(jqXHR);
          }
        },

        blockUI: function (options) {
          if (options.blockUI) {
            if (options.blockUI === true) { //block whole page
              app.ui.setBusy();
            } else { //block an element
              app.ui.setBusy(options.blockUI);
            }
          }
        },

        unblockUI: function (options) {
          if (options.blockUI) {
            if (options.blockUI === true) { //unblock whole page
              app.ui.clearBusy();
            } else { //unblock an element
              app.ui.clearBusy(options.blockUI);
            }
          }
        },

        ajaxSendHandler: function (event, request, settings) {
          var token = app.security.antiForgery.getToken();
          if (!token) {
            return;
          }

          if (!app.security.antiForgery.shouldSendToken(settings)) {
            return;
          }

          if (!settings.headers || settings.headers[app.security.antiForgery.tokenHeaderName] === undefined) {
            request.setRequestHeader(app.security.antiForgery.tokenHeaderName, token);
          }
        }
      });

      $(document).ajaxSend(function (event, request, settings) {
        return app.ajax.ajaxSendHandler(event, request, settings);
      });

      /* JQUERY PLUGIN ENHANCEMENTS ********************************************/

      /* jQuery Form Plugin 
       * http://www.malsup.com/jquery/form/
       */

      // appAjaxForm -> uses ajaxForm ------------------------------------------

      if ($.fn.ajaxForm) {
        $.fn.appAjaxForm = function (userOptions) {
          userOptions = userOptions || {};

          var options = $.extend({}, $.fn.appAjaxForm.defaults, userOptions);

          options.beforeSubmit = function () {
            app.ajax.blockUI(options);
            userOptions.beforeSubmit && userOptions.beforeSubmit.apply(this, arguments);
          };

          options.success = function (data) {
            app.ajax.handleResponse(data, userOptions);
          };

          //TODO: Error?

          options.complete = function () {
            app.ajax.unblockUI(options);
            userOptions.complete && userOptions.complete.apply(this, arguments);
          };

          return this.ajaxForm(options);
        };

        $.fn.appAjaxForm.defaults = {
          method: 'POST'
        };
      }

      app.event.on('app.dynamicScriptsInitialized', function () {
        app.ajax.defaultError.message = app.localization.appWeb('DefaultError');
        app.ajax.defaultError.details = app.localization.appWeb('DefaultErrorDetail');
        app.ajax.defaultError401.message = app.localization.appWeb('DefaultError401');
        app.ajax.defaultError401.details = app.localization.appWeb('DefaultErrorDetail401');
        app.ajax.defaultError403.message = app.localization.appWeb('DefaultError403');
        app.ajax.defaultError403.details = app.localization.appWeb('DefaultErrorDetail403');
        app.ajax.defaultError404.message = app.localization.appWeb('DefaultError404');
        app.ajax.defaultError404.details = app.localization.appWeb('DefaultErrorDetail404');
      });

      return app;
    })();
  });
}(typeof define === 'function' && define.amd
  ? define
  : function (deps, factory) {
    if (typeof module !== 'undefined' && module.exports) {
      module.exports = factory(require('jquery'), require('app-web-resources'));
    } else {
      window.app = factory(window.jQuery, window.app);
    }
  }));
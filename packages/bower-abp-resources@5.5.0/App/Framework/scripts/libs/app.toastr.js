(function (define) {
  define(['toastr', 'app-web-resources'], function (toastr, app) {
    return (function () {

      if (!toastr) {
        return;
      }

      if (!app) {
        return;
      }

      /* DEFAULTS *************************************************/

      toastr.options.positionClass = 'toast-bottom-right';

      /* NOTIFICATION *********************************************/

      var showNotification = function (type, message, title, options) {
        toastr[type](message, title, options);
      };

      app.notify.success = function (message, title, options) {
        showNotification('success', message, title, options);
      };

      app.notify.info = function (message, title, options) {
        showNotification('info', message, title, options);
      };

      app.notify.warn = function (message, title, options) {
        showNotification('warning', message, title, options);
      };

      app.notify.error = function (message, title, options) {
        showNotification('error', message, title, options);
      };

      return app;
    })();
  });
}(typeof define === 'function' && define.amd
  ? define
  : function (deps, factory) {
    if (typeof module !== 'undefined' && module.exports) {
      module.exports = factory(require('toastr'), require('app-web-resources'));
    } else {
      window.app = factory(window.toastr, window.app);
    }
  }));

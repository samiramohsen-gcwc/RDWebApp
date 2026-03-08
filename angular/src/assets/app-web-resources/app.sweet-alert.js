var app = app || {};
(function () {
    var showMessage = function (type, message, title, options) {

        if (!title) {
            title = message;
            message = undefined;
        }

        options = options || {};
        options.title = title;
        options.icon = type;
        options.confirmButtonText = options.confirmButtonText || app.localization.localize('Ok', 'Template');

        if (options.isHtml) {
            options.html = message;
        } else {
            options.text = message;
        }

        const { isHtml, ...optionsSafe } = options;
        return Swal.fire(optionsSafe);
    };

    app.message.info = function (message, title, options) {
        return showMessage('info', message, title, options);
    };

    app.message.success = function (message, title, options) {
        return showMessage('success', message, title, options);
    };

    app.message.warn = function (message, title, options) {
        return showMessage('warning', message, title, options);
    };

    app.message.error = function (message, title, options) {
        return showMessage('error', message, title, options);
    };

    app.message.confirm = function (message, title, callback, options) {
        options = options || {};
        options.title = title ? title : app.localization.localize('AreYouSure', 'Template');
        options.icon = 'warning';

        options.confirmButtonText = options.confirmButtonText || app.localization.localize('Yes', 'Template');
        options.cancelButtonText = options.cancelButtonText || app.localization.localize('Cancel', 'Template');
        options.showCancelButton = true;

        if (options.isHtml) {
            options.html = message;
        } else {
            options.text = message;
        }
        const { isHtml, ...optionsSafe } = options;
        return Swal.fire(optionsSafe).then(function(result) {
            callback && callback(result.value);
        });
    };
})();

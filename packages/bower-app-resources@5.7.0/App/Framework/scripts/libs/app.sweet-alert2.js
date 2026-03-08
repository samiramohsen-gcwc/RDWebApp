var app = app || {};
(function ($) {
    if (!sweetAlert || !$) {
        return;
    }

    /* DEFAULTS *************************************************/

    app.libs = app.libs || {};
    app.libs.sweetAlert = {
        config: {
            'default': {

            },
            info: {
                icon: 'info'
            },
            success: {
                icon: 'success'
            },
            warn: {
                icon: 'warning'
            },
            error: {
                icon: 'error'
            },
            confirm: {
                icon: 'warning',
                title: 'Are you sure?',
                buttons: ['Cancel', 'Yes']
            }
        }
    };

    /* MESSAGE **************************************************/

    var showMessage = function (type, message, title, callback, options) {
        options = options || {};
        var messageContent = {};
        if(title){
            messageContent.title = title;
        }

        messageContent.text = message;

        var opts = $.extend(
            {},
            app.libs.sweetAlert.config['default'],
            app.libs.sweetAlert.config[type],
            messageContent,
            options
        );

        return $.Deferred(($dfd) => {
            Swal.fire(opts).then((result) => {
                callback && callback(result);
                $dfd.resolve(result)
            });
        });
    };

    app.message.info = function (message, title, options) {
        return showMessage('info', message, title, null, options);
    };

    app.message.success = function (message, title, options) {
        return showMessage('success', message, title, null, options);
    };

    app.message.warn = function (message, title, options) {
        return showMessage('warn', message, title, null, options);
    };

    app.message.error = function (message, title, options) {
        return showMessage('error', message, title, null, options);
    };

    app.message.confirm = function (message, title, callback, options) {
        options = options || {};
        options.showCancelButton = true;

        const confirmFunc = (result) => {
            let isCancelled = result.dismiss === Swal.DismissReason.cancel;

            return callback && callback(result.isConfirmed, isCancelled);
        }

        return showMessage('confirm', message, title, confirmFunc, options);
    };

    app.event.on('app.dynamicScriptsInitialized', function () {
        app.libs.sweetAlert.config.confirm.title = app.localization.appWeb('AreYouSure');
        app.libs.sweetAlert.config.confirm.buttons = [app.localization.appWeb('Cancel'), app.localization.appWeb('Yes')];
    });

})(jQuery);
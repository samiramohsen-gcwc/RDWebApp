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

        if (options.isHtml) {
            delete options.isHtml;
            var el = document.createElement('div');
            //https://github.com/t4t5/sweetalert/issues/842
            el.style = 'position: relative;';
            el.innerHTML = message;

            messageContent.content = el;
        } else {
            messageContent.text = message;
        }

        var opts = $.extend(
            {},
            app.libs.sweetAlert.config['default'],
            app.libs.sweetAlert.config[type],
            messageContent,
            options
        );

        return $.Deferred(function ($dfd) {
            sweetAlert(opts).then(function (isConfirmed) {
                callback && callback(isConfirmed);
                $dfd.resolve(isConfirmed);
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
        return showMessage('confirm', message, title, callback, options);
    };

    app.event.on('app.dynamicScriptsInitialized', function () {
        app.libs.sweetAlert.config.confirm.title = app.localization.appWeb('AreYouSure');
        app.libs.sweetAlert.config.confirm.buttons = [app.localization.appWeb('Cancel'), app.localization.appWeb('Yes')];
    });

})(jQuery);
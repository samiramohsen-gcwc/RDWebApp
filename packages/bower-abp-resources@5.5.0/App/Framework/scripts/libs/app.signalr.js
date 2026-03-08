var app = app || {};
(function ($) {

    //Check if SignalR is defined
    if (!$ || !$.connection) {
        return;
    }

    //Create namespaces
    app.signalr = app.signalr || {};
    app.signalr.hubs = app.signalr.hubs || {};

    //Get the common hub
    app.signalr.hubs.common = $.connection.appCommonHub;

    var commonHub = app.signalr.hubs.common;
    if (!commonHub) {
        return;
    }

    //Register to get notifications
    commonHub.client.getNotification = function (notification) {
        app.event.trigger('app.notifications.received', notification);
    };

    //Connect to the server
    app.signalr.connect = function() {
        $.connection.hub.start().done(function () {
            app.log.debug('Connected to SignalR server!'); //TODO: Remove log
            app.event.trigger('app.signalr.connected');
            commonHub.server.register().done(function () {
                app.log.debug('Registered to the SignalR server!'); //TODO: Remove log
            });
        });
    };

    if (app.signalr.autoConnect === undefined) {
        app.signalr.autoConnect = true;
    }

    if (app.signalr.autoConnect) {
        app.signalr.connect();
    }

    //reconnect if hub disconnects
    $.connection.hub.disconnected(function () {
        if (!app.signalr.autoConnect) {
            return;
        }

        setTimeout(function () {
            if ($.connection.hub.state === $.signalR.connectionState.disconnected) {
                $.connection.hub.start();
            }
        }, 5000);
    });

})(jQuery);
var app = app || {};
(function () {

    // Check if SignalR is defined
    if (!signalR) {
        return;
    }

    // Create namespaces
    app.signalr = app.signalr || {};
    app.signalr.hubs = app.signalr.hubs || {};
    app.signalr.reconnectTime = app.signalr.reconnectTime || 5000;
    app.signalr.maxTries = app.signalr.maxTries || 8;
    app.signalr.increaseReconnectTime = app.signalr.increaseReconnectTime || function (time) {
        return time * 2;
    };
    app.signalr.withUrlOptions = app.signalr.withUrlOptions || {}; 

    // Configure the connection for app.signalr.hubs.common
    function configureConnection(connection) {
        // Set the common hub
        app.signalr.hubs.common = connection;

        let tries = 1;
        let reconnectTime = app.signalr.reconnectTime;

        // Reconnect loop
        function tryReconnect() {
            if (tries <= app.signalr.maxTries) {
                connection.start()
                    .then(function () {
                        reconnectTime = app.signalr.reconnectTime;
                        tries = 1;
                        console.log('Reconnected to SignalR server!');
                        app.event.trigger('app.signalr.reconnected');
                    }).catch(function () {
                    tries += 1;
                    reconnectTime = app.signalr.increaseReconnectTime(reconnectTime);
                    setTimeout(function () {
                            tryReconnect()
                        },
                        reconnectTime
                    );
                });
            }
        }

        // Reconnect if hub disconnects
        connection.onclose(function (e) {
            if (e) {
                app.log.debug('Connection closed with error: ' + e);
            } else {
                app.log.debug('Disconnected');
            }

            if (!app.signalr.autoReconnect) {
                return;
            }
            
            app.event.trigger('app.signalr.disconnected');
            tryReconnect();
        });

        // Register to get notifications
        connection.on('getNotification', function (notification) {
            app.event.trigger('app.notifications.received', notification);
        });
    }

    // Connect to the server for app.signalr.hubs.common
    function connect() {
        var url = app.signalr.url || (app.appPath + 'signalr');

        // Start the connection
        startConnection(url, configureConnection)
            .then(function (connection) {
                app.log.debug('Connected to SignalR server!'); //TODO: Remove log
                app.event.trigger('app.signalr.connected');
                // Call the Register method on the hub
                connection.invoke('register').then(function () {
                    app.log.debug('Registered to the SignalR server!'); //TODO: Remove log
                });
            })
            .catch(function (error) {
                app.log.debug(error.message);
            });
    }

    // Starts a connection with transport fallback - if the connection cannot be started using
    // the webSockets transport the function will fallback to the serverSentEvents transport and
    // if this does not work it will try longPolling. If the connection cannot be started using
    // any of the available transports the function will return a rejected Promise.
    function startConnection(url, configureConnection) {
        if (app.signalr.remoteServiceBaseUrl) {
            url = app.signalr.remoteServiceBaseUrl + url;
        }

        // Add query string: https://github.com/aspnet/SignalR/issues/680
        if (app.signalr.qs) {
            url += (url.indexOf('?') == -1 ? '?' : '&') + app.signalr.qs;
        }

        return function start(transport) {
            app.log.debug('Starting connection using ' + signalR.HttpTransportType[transport] + ' transport');
            app.signalr.withUrlOptions.transport = transport;
            var connection = new signalR.HubConnectionBuilder()
                .withUrl(url, app.signalr.withUrlOptions)
                .build();

            if (configureConnection && typeof configureConnection === 'function') {
                configureConnection(connection);
            }

            return connection.start()
                .then(function () {
                    return connection;
                })
                .catch(function (error) {
                    app.log.debug('Cannot start the connection using ' + signalR.HttpTransportType[transport] + ' transport. ' + error.message);
                    if (transport !== signalR.HttpTransportType.LongPolling) {
                        return start(transport + 1);
                    }

                    return Promise.reject(error);
                });
        }(signalR.HttpTransportType.WebSockets);
    }

    app.signalr.autoConnect = app.signalr.autoConnect === undefined ? true : app.signalr.autoConnect;
    app.signalr.autoReconnect = app.signalr.autoReconnect === undefined ? true : app.signalr.autoReconnect;
    app.signalr.connect = app.signalr.connect || connect;
    app.signalr.startConnection = app.signalr.startConnection || startConnection;

    if (app.signalr.autoConnect && !app.signalr.hubs.common) {
        app.signalr.connect();
    }
})();

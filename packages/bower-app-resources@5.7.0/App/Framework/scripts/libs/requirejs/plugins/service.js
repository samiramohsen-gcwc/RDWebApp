define(function () {
    return {
        load: function (name, req, onload, config) {
            var url = app.appPath + 'api/AppServiceProxies/Get?name=' + name;
            req([url], function (value) {
                onload(value);
            });
        }
    };
});
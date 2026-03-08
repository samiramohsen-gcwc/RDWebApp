var app = app || {};
(function () {
    if (!moment || !moment.tz) {
        return;
    }

    /* DEFAULTS *************************************************/

    app.timing = app.timing || {};

    /* FUNCTIONS **************************************************/

    app.timing.convertToUserTimezone = function (date) {
        var momentDate = moment(date);
        var targetDate = momentDate.clone().tz(app.timing.timeZoneInfo.iana.timeZoneId);
        return targetDate;
    };

})();
import {Injectable} from '@angular/core';
import {AppLocalizationService} from '@app/shared/common/localization/app-localization.service';
// import * as moment from 'moment';
// import { tz } from 'moment-timezone';
import * as moment from 'moment-timezone';


@Injectable()
export class DateTimeService {

    constructor(private _appLocalizationService: AppLocalizationService) {

    }

    createDateRangePickerOptions(): any {
        let options = {
            locale: {
                format: 'L',
                applyLabel: this._appLocalizationService.l('Apply'),
                cancelLabel: this._appLocalizationService.l('Cancel'),
                customRangeLabel: this._appLocalizationService.l('CustomRange')
            },
            min: this.fromISODateString('2015-05-01'),
            minDate: this.fromISODateString('2015-05-01'),
            max: this.getDate(),
            maxDate: this.getDate(),
            opens: 'left',
            ranges: {}
        };

        options.ranges[this._appLocalizationService.l('Today')] = [this.getStartOfDay(), this.getEndOfDay()];
        options.ranges[this._appLocalizationService.l('Yesterday')] = [this.minusDays(this.getStartOfDay(), 1), this.minusDays(this.getEndOfDay(), 1)];
        options.ranges[this._appLocalizationService.l('Last7Days')] = [this.minusDays(this.getStartOfDay(), 6), this.getEndOfDay()];
        options.ranges[this._appLocalizationService.l('Last30Days')] = [this.minusDays(this.getStartOfDay(), 29), this.getEndOfDay()];
        options.ranges[this._appLocalizationService.l('ThisMonth')] = [this.getDate().startOf('month'), this.getDate().endOf('month')];
        options.ranges[this._appLocalizationService.l('LastMonth')] = [this.getDate().startOf('month').subtract({months: 1}), this.getDate().endOf('month').subtract({months: 1})];

        return options;
    }

    getDate(): moment.Moment {
        if (app.clock.provider.supportsMultipleTimezone) {
            // return DateTime.local().setZone(app.timing.timeZoneInfo.iana.timeZoneId);
            return moment().local().tz(app.timing.timeZoneInfo.iana.timeZoneId);
        } else {
            return moment().local();
        }
    }

    getUTCDate(): moment.Moment {
        return moment.utc();
    }

    getYear(): number {
        return this.getDate().year();
    }

    getStartOfDay(): moment.Moment {
        return this.getDate().startOf('day');
    }

    getStartOfDayForDate(date: moment.Moment | Date): moment.Moment {
        if (!date) {
            return date as moment.Moment;
        }

        if (date instanceof Date) {
            return this.getStartOfDayForDate(this.fromJSDate(date));
        }

        return date.startOf('day');
    }

    getStartOfDayMinusDays(daysFromNow: number): moment.Moment {
        let date = this.getDate();
        let newDate = this.minusDays(date, daysFromNow);
        return this.getEndOfDayForDate(newDate);
    }

    getEndOfDay(): moment.Moment {
        return this.getDate().endOf('day');
    }

    getEndOfDayForDate(date: moment.Moment | Date): moment.Moment {
        if (!date) {
            return date as moment.Moment;
        }

        if (date instanceof Date) {
            return this.getEndOfDayForDate(this.fromJSDate(date));
        }

        return date.endOf('day');
    }

    getEndOfDayPlusDays(daysFromNow: number): moment.Moment {
        let date = this.getDate();
        let newDate = this.plusDays(date, daysFromNow);
        return this.getEndOfDayForDate(newDate);
    }

    getEndOfDayMinusDays(daysFromNow: number): moment.Moment {
        let date = this.getDate();
        let newDate = this.minusDays(date, daysFromNow);
        return this.getEndOfDayForDate(newDate);
    }

    plusDays(date: moment.Moment | Date, dayCount: number): moment.Moment {
        if (date instanceof Date) {
            return this.plusDays(this.fromJSDate(date), dayCount);
        }

        return date.add({days: dayCount});
    }

    plusSeconds(date: moment.Moment, seconds: number) {
        if (!date) {
            return date;
        }

        if (date instanceof Date) {
            return this.plusSeconds(this.fromJSDate(date), seconds);
        }

        return date.add({seconds: seconds});
    }

    minusDays(date: moment.Moment, dayCount: number): moment.Moment {
        return date.subtract({days: dayCount});
    }

    fromISODateString(date: string): moment.Moment {
        return moment(date);
    }

    formatISODateString(dateText: string, format: string): string {
        let date = this.fromISODateString(dateText);
        return date.format(format);
    }

    formatJSDate(jsDate: Date, format: string): string {
        let date = moment(jsDate);
        return date.format(format);
    }

    formatDate(date: moment.Moment | Date, format: string): string {
        if (date instanceof Date) {
            return this.formatDate(this.fromJSDate(date), format);
        }

        return date.format(format);
    }

    getDiffInSeconds(maxDate: moment.Moment | Date, minDate: moment.Moment | Date) {
        if (maxDate instanceof Date && minDate instanceof Date) {
            return this.getDiffInSeconds(this.fromJSDate(maxDate), this.fromJSDate(minDate));
        }

        return (maxDate as moment.Moment).diff(minDate as moment.Moment, 'seconds');
    }

    createJSDate(year: number, month: number, day: number): Date {
        return this.createDate(year, month, day).toDate();
    }

    createDate(year: number, month: number, day: number): moment.Moment {
        if (app.clock.provider.supportsMultipleTimezone) {
            return moment.utc([year, month + 1, day]);
        } else {
            return moment([year, month + 1, day]);
        }
    }

    createUtcDate(year: number, month: number, day: number): moment.Moment {
        return moment.utc([year, month + 1, day]);
    }

    toUtcDate(date: moment.Moment | Date): any {
        if (date instanceof Date) {
            return this.createUtcDate(date.getFullYear(), date.getMonth(), date.getDate()).toDate();
        }

        return this.createUtcDate(date.year(), date.month(), date.day());
    }

    fromJSDate(date: Date): moment.Moment {
        return moment(date);
    }

    fromNow(date: moment.Moment | Date): string {
        if (moment.isMoment(date)) {
            return date.fromNow();
        }
        return this.fromNow(moment(date));
    }

    timeFromStringDate(date: string): number {
        if (date && date !== '') {
            return moment(new Date(date)).valueOf();
        } else {
            return null;
        }
    }
}

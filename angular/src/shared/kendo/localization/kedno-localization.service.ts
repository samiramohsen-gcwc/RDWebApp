import { MessageService } from '@progress/kendo-angular-l10n';
import { Inject, Injectable } from '@angular/core';
import { Messages } from './messages/messages';
import { HttpClient, HttpHandler } from '@angular/common/http';

let data = {};

@Injectable()
export class KendoLocalizationService extends MessageService {
    public localeId = 'en';

    public set language(value: string) {
        data = {};
        if (value.startsWith('ar')) {
            value = 'ar';
            data = Messages.Arabic;
        } else {
            value = 'en';
            data = Messages.Defualt;
        }
        const lang = data[value];
        if (lang) {
            this.localeId = value;
            this.notify(lang.rtl);
        }
    }

    public get language(): string {
        return this.localeId;
    }

    private get messages(): any {
        const lang = data[this.localeId];

        if (lang) {
            return lang.messages;
        }
    }

    public get(key: string): string {
        if (this.messages && this.messages[key]) {
            return this.messages[key];
        } else {
            return '';
        }
    }
}

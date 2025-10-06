import { Pipe, PipeTransform } from '@angular/core';
import { TranslateModule, TranslateService } from '@ngx-translate/core';

@Pipe({
  name: 'timeAgo',
  standalone: true
})
export class TimeAgoPipe implements PipeTransform {
    constructor(private ts: TranslateService) {

    }
    transform(timeDiff: number): string {
        if (!timeDiff || timeDiff < 0) {
            return this.ts.instant('Never');
        }
        // const now = new Date().getTime();
        // const timeDiff = now - value;
        const seconds = Math.floor(timeDiff / 1000);
        const minutes = Math.floor(seconds / 60);
        const hours = Math.floor(minutes / 60);
        const days = Math.floor(hours / 24);
        const months = Math.floor(days / 30);
        const years = Math.floor(months / 12);

        if (seconds < 60) {
            return seconds <= 1 ? this.ts.instant('just now') : this.ts.instant(`${seconds} seconds ago`);
        } else if (minutes < 60) {
            return minutes <= 1 ? this.ts.instant('a minute ago') : this.ts.instant(`${minutes} minutes ago`);
        } else if (hours < 24) {
            return hours <= 1 ? this.ts.instant('an hour ago') : this.ts.instant(`${hours} hours ago`);
        } else if (days < 30) {
            return days <= 1 ? this.ts.instant('a day ago') : this.ts.instant(`${days} days ago`);
        } else if (months < 12) {
            return months <= 1 ? this.ts.instant('a month ago') : this.ts.instant(`${months} months ago`);
        } else {
            return years <= 1 ? this.ts.instant('a year ago') : this.ts.instant(`${years} years ago`);
        }
    }
}
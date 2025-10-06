import { Injectable } from "@angular/core";
import { EventListenerConfigDto, EventListenerDto, EventTargetDto, ImportEventListenerDto } from "../model/config.model";

@Injectable({ providedIn: 'root' })
export class ConfigValidator {
    constructor() {}

    validateListener(listener: EventListenerDto) {
        if (!this.check(listener.EntityName)) {
            return false;
        }
        if (!this.check(listener.Destination)) {
            return false;
        }
        if (!this.check(listener.Frequency)) {
            return false;
        }
        if (!this.check(listener.GroupName)) {
            return false;
        }
        if (!this.check(listener.Destination)) {
            return false;
        }
        return true;
    }

    validateEventConfig(config: EventListenerConfigDto) {
        if (!this.check(config.EventType)) {
            return false;
        }
        if (!this.check(config.Data)) {
            return false;
        }
        return true;
    }

    validateEventTarget(target: EventTargetDto) {
        if (!this.check(target.EventClass)) {
            return false;
        }
        if (!this.check(target.Destination)) {
            return false;
        }
        if (this.check(target.Format)) {
            return false;
        }
        if (this.check(target.Type)) {
            return false;
        }
        return true;
    }

    validateImportListener(listener: ImportEventListenerDto) {
        if (!this.check(listener.Name)) {
            return false;
        }
        if (!this.check(listener.TopicName)) {
            return false;
        }
        return true;
    }

    check(input: string) {
        if (input == null || input == undefined || input == '') {
            return false;
        }
        return true;
    }

    checkNum(input: number) {
        if (input == null || input == undefined || input == 0) {
            return false;
        }
        return true;
    }

}
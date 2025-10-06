import { inject } from "@angular/core";
import { ActivatedRouteSnapshot, CanActivateFn, Router, RouterStateSnapshot } from "@angular/router";
import { AppUserData } from "../model/access.model";
import { CONSTANTS, ROLES } from "../model/constants";

export function canLoadPage(roles?: string[]): CanActivateFn {
    return async (
        route: ActivatedRouteSnapshot,
        state: RouterStateSnapshot
    ) => {
        return true;
    }
}

// function logout(sso: SsoService) {
//     sso.logout(`${window.location.origin}/#/error-page/210`);
// }

function accessDenied(router: Router) {
    router.navigate(['error-page', 'no_access']);
}

async function checkRoles(roles: string[], user: AppUserData) {
    if (!roles || !user) {
        return false;
    }
    if (roles.length == 0 && roles[0] == ROLES.any) {
        return true;
    }
    let result = false;
    if (user && user.roles) {
        roles.forEach((role: string) => {
            let _r = user.roles?.filter(r => r.name == role) || [];
            if (_r.length > 0) {
                result = true;
            } else {
                console.log(`User does not have role ${role}`);
            }
        });
    }
    return result;
}

// async function validateUser (as: AccessService) {
//     return new Promise((resolve, reject) => {
//         as.validateUser()
//         .subscribe({
//             next: (res: any) => {
//                 as.setUser(res.data as AppUserData);
//                 as.userSubject.next(res.data as AppUserData);
//                 resolve({});
//             },
//             error: (err: any) => {
//                 console.log(err);
//                 resolve(err);
//             }
//         });
//     });
// }
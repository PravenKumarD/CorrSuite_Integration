import { HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';

export const demoInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn) => {

    if (req.url != "/api/global/configurations123") {
        // const company = ss.getData("_company") || '';
        // return from (keySer.getToken()).pipe(mergeMap((token: string) => {
        //     const authReq = req.clone({
        //         setHeaders: {
        //             Authorization: `Bearer ${token}`,
        //             company: company
        //         }
        //     });
        //     return next(authReq);
        // }));
        return next(req);
    } else {
        return next(req);
    }
};
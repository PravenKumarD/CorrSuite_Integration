namespace corr.integration.api.Middleware;

public class AuthMiddleware {
    RequestDelegate _next;
    public AuthMiddleware(RequestDelegate next) {
        _next = next;
    }

    public async Task Invoke(HttpContext context, IServiceProvider serviceProvider) {
        // sessionHandler.SetCompanyUser(new CompanyUser() {
        //     Company = "MyCompany",
        //     UserCode = "RadUser"
        // });
        // sessionHandler.SetCompany(new Company() {
        //     CompanyNumber = 1,
        //     PlantCode = "2"
        // });
        await _next(context);
    }
}
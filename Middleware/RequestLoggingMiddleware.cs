namespace UserManagementAPI.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Logic before the controller
            Console.WriteLine($"[Log]: Incoming request: {context.Request.Method} {context.Request.Path}");

            await _next(context);

            // Logic after the controller
            Console.WriteLine($"[Log]: Request finished with status: {context.Response.StatusCode}");
        }
    }
}
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SwiftCart.Infrastructure.Exceptions
{
    public class ExceptionHandlerMiddleware : Exception
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;

        public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (FormatException ex)
            {
                _logger.LogError(ex, "Format error");
                context.Response.Redirect("/Account/Login?error=format");
            }
            catch (AutoMapperMappingException ex)
            {
                _logger.LogError(ex, "Mapping error");
                context.Response.Redirect("/Home/Error?type=mapping");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error");
                context.Response.Redirect("/Home/Error");
            }
        }

    }
}

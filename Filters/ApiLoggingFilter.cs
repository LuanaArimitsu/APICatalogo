using Microsoft.AspNetCore.Mvc.Filters;

namespace APICatalogo.Filters
{
    public class ApiLoggingFilter : IActionFilter
    {
        private readonly ILogger<ApiLoggingFilter> _logger;

        public ApiLoggingFilter(ILogger<ApiLoggingFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            //executa antes da Action assincrona
            _logger.LogInformation("Executando OnActionExecuting");
            _logger.LogInformation("Ação executada: {ActionName}", context.ActionDescriptor.DisplayName);
            _logger.LogInformation($"{DateTime.Now.ToLongTimeString()}");
            _logger.LogInformation($"ModelState : {context.ModelState.IsValid}");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            //executa depois da Action assincrona
            _logger.LogInformation("Executando OnActionExecuted");
            _logger.LogInformation($"{DateTime.Now.ToLongTimeString()}");
            _logger.LogInformation($"StatusCode : {context.HttpContext.Response.StatusCode}");
        }
    }
}

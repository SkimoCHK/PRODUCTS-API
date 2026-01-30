using ProductApi.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Dynamic;
using System.Text.Json;

namespace ProductApi.Middlewares
{
  public class ExceptionHandlingMiddleware
  {
    private readonly RequestDelegate _next;
    public ExceptionHandlingMiddleware(RequestDelegate next)
      => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
      try
      {
        await _next(context);
      }
      catch (Exception ex)
      {
        await HandleExceptionAsync(context,ex);
      }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception ex)
    {

      context.Response.ContentType = "application/json";
      dynamic responseException = new ExpandoObject();

      if (ex is HttpResponseException exception)
      {
        context.Response.StatusCode = exception.StatusCode;
        responseException.Statuscode = exception.StatusCode;
        responseException.Message = exception.Message;
        responseException.Errors = exception.DataError;
      }
      else
      {
        context.Response.StatusCode = 500;
        responseException.Message = "Error en el servidor, intentelo más tarde.";
        responseException.InternalExceptionMessage = ex.Message;
        responseException.ClassNameException = ex.GetType().FullName;
      }

      return context.Response.WriteAsync(JsonSerializer.Serialize(responseException as ExpandoObject));

    }
  }
}

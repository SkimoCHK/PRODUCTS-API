namespace ProductApi.Exceptions
{
  public class HttpResponseException : Exception
  {
    public int StatusCode { get; }
    public object? DataError { get; set; }
    public string? Message {  get; set; }

    public HttpResponseException(int statusCode, object? dataError, string? message)
    {
      StatusCode = statusCode;
      DataError = dataError;
      Message = message;
    }
    public HttpResponseException(int statusCode, object dataError)
    {
      StatusCode = statusCode;
      DataError = dataError;
    }
    public HttpResponseException(int statusCode, string message) 
    {
      StatusCode = statusCode;
      Message = message;
    }

  }
}

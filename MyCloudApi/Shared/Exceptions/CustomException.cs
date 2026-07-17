namespace MyCloudApi.Shared.MiddleWares
{
    public abstract class CustomException(string message, int statusCode) : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
    }

    public class NotFoundException(string message) : CustomException(message,404){}
    public class BadRequestException(string message) : CustomException(message,400){}
    public class UnauthorizedException(string message) : CustomException(message, 401) { }
}

namespace MyCloudApi.Authentication.Model
{
    public class TokenRequest
    {
        public required string Email {get;set;}
        public required string RefreshToken {get;set;} 
    }
}
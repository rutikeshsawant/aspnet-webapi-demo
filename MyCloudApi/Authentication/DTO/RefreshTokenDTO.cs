namespace MyCloudApi.Authentication.DTO
{
    public class RefreshTokenDTO
    {
        public required string AccessToken {get;set;}
        public required string RefreshToken{get;set;}
    }
}
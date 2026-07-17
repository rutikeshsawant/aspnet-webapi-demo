
using Microsoft.AspNetCore.Identity.Data;
using MyCloudApi.Authentication.DTO;
using MyCloudApi.Authentication.Model;

namespace MyCloudApi.Authentication.Services
{
    public interface IAuthService
    {
        public void AddRefreshToken(RefreshTokenModel refreshTokenModel);
        public RefreshTokenModel FindToken(TokenRequest request);
        public List<RefreshTokenModel> GetActiveRefreshTokensByUserId(long userId);
        public RefreshTokenDTO ValidateLoginRequest(LoginRequest loginRequest);
        public RefreshTokenDTO RefreshAccessToken(TokenRequest tokenRequest);
    }
}

using MyCloudApi.Authentication.Model;
using MyCloudApi.TempData;

namespace MyCloudApi.Authentication.Repository
{
    public class AuthRepository:IAuthRepository
    {
        public void AddRefreshToken(RefreshTokenModel refreshTokenModel)
        {
            TokenDataService.RefreshTokens.Add(refreshTokenModel);
        }

        public RefreshTokenModel FindToken(TokenRequest request)
        {
            return TokenDataService.RefreshTokens.FirstOrDefault(x => x.RefreshToken == request.RefreshToken);
        }

        public List<RefreshTokenModel> GetActiveRefreshTokensByUserId(long userId)
        {
            return TokenDataService.RefreshTokens.FindAll(x=>x.UserId == userId && x.IsActive);
        }
    }
}
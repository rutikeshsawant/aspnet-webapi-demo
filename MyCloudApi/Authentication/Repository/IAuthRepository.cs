using MyCloudApi.Authentication.Model;

namespace MyCloudApi.Authentication.Repository
{
    public interface IAuthRepository
    {
        public void AddRefreshToken(RefreshTokenModel refreshTokenModel);
        public RefreshTokenModel FindToken(TokenRequest request);
        public List<RefreshTokenModel> GetActiveRefreshTokensByUserId(long userId);
    }
}
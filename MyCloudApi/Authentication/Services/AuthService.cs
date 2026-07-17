using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;
using MyCloudApi.Authentication.DTO;
using MyCloudApi.Authentication.Model;
using MyCloudApi.Authentication.Repository;
using MyCloudApi.Shared.MiddleWares;

namespace MyCloudApi.Authentication.Services
{
    public class AuthService(IConfiguration configuration ,IAuthRepository authRepository) : IAuthService
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly IAuthRepository _authRepository = authRepository;

        public void AddRefreshToken(RefreshTokenModel refreshTokenModel) =>  _authRepository.AddRefreshToken(refreshTokenModel);

        public RefreshTokenModel FindToken(TokenRequest request) =>  _authRepository.FindToken(request);

        public List<RefreshTokenModel> GetActiveRefreshTokensByUserId(long userId) => _authRepository.GetActiveRefreshTokensByUserId(userId);

        public RefreshTokenDTO ValidateLoginRequest(LoginRequest loginRequest)
        {
            if(string.IsNullOrEmpty(loginRequest.Email) || string.IsNullOrEmpty(loginRequest.Password))
            {
                throw new BadRequestException("Email and password are required fields.");
            }

            if(loginRequest.Email == "abc@gmail.com" && loginRequest.Password == "123")
            {
                var accessToken = GenerateJWT(loginRequest.Email);
                var refreshToken = GenerateSecureRefreshToken();
                return new RefreshTokenDTO{ AccessToken = accessToken, RefreshToken = refreshToken };
            }
            else
            {
                throw new UnauthorizedException("Invalid Credentials");             
            }

        }

        public RefreshTokenDTO RefreshAccessToken(TokenRequest tokenRequest)
        {
            var token = _authRepository.FindToken(tokenRequest) ?? throw new UnauthorizedException("Invalid refresh token");

            if (token.IsUsed || token.IsRevoked)
            {
                var userTokens = _authRepository.GetActiveRefreshTokensByUserId(token.UserId);

                foreach (var item in userTokens)
                {
                    item.IsRevoked = true; 
                }

                throw new UnauthorizedException("Please log in again.");
            }

            if (token.ExpiryDate < DateTime.UtcNow)
            {
                throw new UnauthorizedException("Session expired.");
            }

            var newRefreshToken = GenerateSecureRefreshToken();
            
            var newRefreshTokenEntity = new RefreshTokenModel
            {
                UserId = token.UserId,
                RefreshToken = newRefreshToken,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsUsed = false,
                IsRevoked = false
            };

            _authRepository.AddRefreshToken(newRefreshTokenEntity);
            var accessToken = GenerateJWT(tokenRequest.Email);

            return new RefreshTokenDTO
            { 
                AccessToken = accessToken, 
                RefreshToken = newRefreshToken 
            };
        }

        private string GenerateJWT(string email)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, "User")
            };

            var token = new JwtSecurityToken( 
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryInMinutes"]!)),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateSecureRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
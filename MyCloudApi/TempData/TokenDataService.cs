using MyCloudApi.Authentication.Model;

namespace MyCloudApi.TempData
{
    public static class TokenDataService
    {
        public static List<RefreshTokenModel> RefreshTokens =
        [

            new() {
                UserId = 101,
                RefreshToken = "d7f8a9e2b1c440a39f67a2b9d1e4c8f5",
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsUsed = false,
                IsRevoked = false,
                IsActive = false
            },

            new() {
                UserId = 101,
                RefreshToken = "3a2b1c4d5e6f7a8b9c0d1e2f3a4b5c6d",
                ExpiryDate = DateTime.UtcNow.AddDays(5),
                IsUsed = true,
                IsRevoked = false,
                IsActive = false
            },

            new() {
                UserId = 102,
                RefreshToken = "9f8e7d6c5b4a3f2e1d0c9b8a7f6e5d4c",
                ExpiryDate = DateTime.UtcNow.AddDays(2),
                IsUsed = false, 
                IsRevoked = true,
                IsActive = false
            },

            new() {
                UserId = 103,
                RefreshToken = "1q2w3e4r5t6y7u8i9o0p1q2w3e4r5t6y",
                ExpiryDate = DateTime.UtcNow.AddDays(-1),
                IsUsed = false,
                IsRevoked = false,
                IsActive = false
            },

            new() {
                UserId = 104,
                RefreshToken = "m1n2b3v4c5x6z7l8k9j0h1g2f3d4s5a6",
                ExpiryDate = DateTime.UtcNow.AddDays(14),
                IsUsed = false,
                IsRevoked = false,
                IsActive = false
            },
            
            new() {
                UserId = 105,
                RefreshToken = "p0o9i8u7y6t5r4e3w2q1m0n9b8v7c6x5",
                ExpiryDate = DateTime.UtcNow.AddDays(3),
                IsUsed = true,
                IsRevoked = true,
                IsActive = false
            },

            new(){
                UserId=106,
                RefreshToken = "UIvrw3FChmQfyRDgqLvp4lK3DrNSIraf9Aa7xEmh0Ek=",
                ExpiryDate = DateTime.UtcNow.AddDays(3),
                IsUsed = false,
                IsRevoked = false,
                IsActive = true
            }
        ];
    }
}


namespace MyCloudApi.Authentication.Model
{
    public class RefreshTokenModel
    {
        public long UserId {get;set;}
        public required string RefreshToken {get;set;} 
        public DateTime ExpiryDate{get;set;}
        public bool IsUsed {get;set;}
        public bool IsRevoked {get;set;}
        public bool IsActive {get;set;}
    }
}
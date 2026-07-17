using Asp.Versioning;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MyCloudApi.Authentication.Model;
using MyCloudApi.Authentication.Services;

namespace MyCloudApi.Authentication.Controllers{

    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [EnableRateLimiting("RateLimiterPolicy")]
    public class LoginController(IAuthService authService) : ControllerBase{
        private readonly IAuthService _authService = authService;

        [HttpPost]
        [MapToApiVersion("1.0")]
        public IActionResult Login([FromBody] LoginRequest loginRequest ){
            var reqTokenDto = _authService.ValidateLoginRequest(loginRequest);
            return Ok(reqTokenDto);
        }

        [HttpPost]
        [MapToApiVersion("2.0")]
        public IActionResult LoginV2([FromBody] LoginRequest loginRequest ){
            var reqTokenDto = _authService.ValidateLoginRequest(loginRequest);
            return Ok(reqTokenDto);
        }

        [HttpPost("tokenRequest")]
        public IActionResult RefreshTokenRequest([FromBody] TokenRequest tokenRequest)
        {
            var reqTokenDto = _authService.RefreshAccessToken(tokenRequest);
            return Ok(reqTokenDto);
        } 
    }
}
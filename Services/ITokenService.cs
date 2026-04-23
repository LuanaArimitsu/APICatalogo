using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace APICatalogo.Services
{
    public interface ITokenService
    {
        //gerar o token de acesso
        JwtSecurityToken GenerateAcsessToken(IEnumerable<Claim> claims, IConfiguration _config);
        //gerar o token de refresh
        string GenerateRefreshToken();
        //extrair as informações das claims do token expirado 
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token, IConfiguration _config);
    }
}

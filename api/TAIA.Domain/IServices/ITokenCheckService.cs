using System.Security.Claims;

namespace TAIA.Domain.IServices
{
    public interface ITokenCheckService
    {
        ClaimsPrincipal CheckToken(string token);
    }
}
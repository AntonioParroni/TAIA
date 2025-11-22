using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using TAIA.Domain.IServices;

namespace TAIA.Api.Middleware
{
    public class UserMiddleware
    {
        private readonly RequestDelegate _next;
        private ILogger<UserMiddleware> _logger;
        private ITokenCheckService _tokenCheckService;
        private string UserToken { get; set; }
        private string UserEmail { get; set; }
        private ClaimsPrincipal TokenIdentity { get; set; }

        public UserMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUserCheckService userCheckService,
            ITokenCheckService tokenCheckService, ILogger<UserMiddleware> logger)
        {
            _logger = logger;
            _tokenCheckService = tokenCheckService;
            if (CheckHeaders(context.Request.Headers["Authorization"]))
            {
                if (CheckToken(CutBearerSetUserToken(context.Request.Headers["Authorization"])))
                {
                    if (await userCheckService.CheckUser(UserEmail))
                    {
                        context.User = TokenIdentity;
                        _logger.LogInformation(
                            "Path: {path} | " + "Method: {method} | " + "User: {user} | " + "Success",
                            context.Request.Path, context.Request.Method, UserEmail);

                        await _next.Invoke(context);
                    }
                    else
                    {
                        _logger.LogWarning("Path: {path} | " + "Method: {method} | " + "User: {user} | " + "Wrong User",
                            context.Request.Path, context.Request.Method, UserEmail);
                        context.Response.StatusCode = 403;
                        await context.Response.WriteAsync("Forbidden");
                    }
                }
                else
                {
                    _logger.LogWarning("Path: {path} | " + "Method: {method} | " + "Invalid Token",
                        context.Request.Path, context.Request.Method);
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized");
                }
            }
            else
            {
                _logger.LogWarning("Path: {path} | " + "Method: {method} | " + "No Authorization Token",
                    context.Request.Path, context.Request.Method);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized");
            }
        }

        private bool CheckHeaders(StringValues header)
        {
            if (header.Count != 0) return true;
            return false;
        }

        private string CutBearerSetUserToken(string crudeToken)
        {
            UserToken = crudeToken.AsSpan().Slice(7).ToString();
            return UserToken;
        }

        private bool CheckToken(string token)
        {
            try
            {
                TokenIdentity = _tokenCheckService.CheckToken(token);
                if (TokenIdentity != null)
                {
                    UserEmail = TokenIdentity?.Claims.FirstOrDefault(c =>
                            c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")
                        ?.Value;
                }
            }
            catch (Exception e)
            {
                _logger.LogWarning("Error Parsing User Token: " + e.Message);
                return false;
            }

            return true;
        }
    }
}
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TAIA.Domain.IServices;

namespace TAIA.App.Services
{
    public class TokenCheckService : ITokenCheckService
    {
        private readonly string _cognitoIdpLink;
        
        public TokenCheckService(IConfiguration configuration)
        {
            _cognitoIdpLink = configuration.GetSection("CognitoIdp").Value;
        }

        public ClaimsPrincipal CheckToken(string token)
        {
            return GetPrincipal(token);
        }

        private ClaimsPrincipal GetPrincipal(string token)
        {
            if (token != null)
            {
                var validationParameters = new TokenValidationParameters
                {
                    ClockSkew = TimeSpan.FromMinutes(5),
                    IssuerSigningKeys = GetCognitoKeys(),
                    RequireSignedTokens = true,
                    RequireExpirationTime = true,
                    ValidateLifetime = true,
                    ValidateAudience = false,
                    ValidAudience = null,
                    ValidateIssuer = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _cognitoIdpLink,
                    SaveSigninToken = true
                };
                try
                {
                    var claimsPrincipal =
                        new JwtSecurityTokenHandler().ValidateToken(token, validationParameters,
                            out var rawValidatedToken);
                    return claimsPrincipal;
                }
                catch (SecurityTokenValidationException stvex)
                {
                    // The token failed validation!
                    throw new SecurityTokenValidationException($"\n Token failed validation: {stvex.Message}");
                }
                catch (ArgumentException argex)
                {
                    // The token was not well-formed or was invalid for some other reason.
                    throw new ArgumentException($"\n Token was invalid: {argex.Message}");
                }
            }

            return null;
        }

        private IList<JsonWebKey> GetCognitoKeys()
        {
            using (StreamReader r = new StreamReader("keys.json"))
            {
                string json = r.ReadToEnd();
                return JsonWebKeySet.Create(json).Keys;
            }
        }
    }
}
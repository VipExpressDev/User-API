using DebtRecoveryUserPlatform.Models;
using DebtRecoveryUserPlatform.Models.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace DebtRecoveryUserPlatform.Services
{
    public class TokenService : ITokenService
    {
        private readonly SymmetricSecurityKey _key;
        public TokenService(IConfiguration config)
        {
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["TokenKey"]));
        }

        public string CreateToken(UserAdministration user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            return buildToken(tokenHandler);
        }

        public string ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _key,
                ValidateIssuer = false,
                ValidateAudience = false,
            }, out SecurityToken validatedToken);
            var jwtToken = (JwtSecurityToken)validatedToken;
            if (jwtToken.ValidTo >= DateTime.Now)
            {
                return buildToken(tokenHandler);
            }
            return null;
        }

        public string buildToken(JwtSecurityTokenHandler tokenHandler)
        {
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                //Add hours is used to compensate for the +2 time zone we are in
                Expires = DateTime.Now.AddHours(2).AddMinutes(15),
                SigningCredentials = creds
            };
            var newToken = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(newToken);
        }
    }
}

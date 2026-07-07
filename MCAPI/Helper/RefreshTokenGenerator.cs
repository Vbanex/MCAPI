using MCAPI.Core.Models;
using System.Security.Cryptography;
using MCAPI.Application.DTOs;

namespace MCAPI.Helper
{
    public static class RefreshTokenGenerator
    {
        public static RefreshToken Generate(string ipAddress, Guid UserId)
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);

            return new RefreshToken
            {
                UserId = UserId,
                Token = Convert.ToBase64String(randomBytes),
                Expires = DateTime.UtcNow.AddDays(7), // refresh token lifetime
                Created = DateTime.UtcNow,
                CreatedByIp = ipAddress
            };
        }
    }
}

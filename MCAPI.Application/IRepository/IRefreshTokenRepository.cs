using MCAPI.Application.DTOs;
using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.IRepository
{
   public interface IRefreshTokenRepository
    {
        Task<RefreshToken> Add(RefreshToken refreshToken);
        Task<RefreshToken> Get(string token);
        Task Update(RefreshToken token);
        Task RevokeByUserId(Guid UserId);
    }
}

using MCAPI.Application.IRepository;
using MCAPI.Core.Models;
using MCAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MCAPI.Infrastructure.Repository
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly MCApiContext _context;

        public RefreshTokenRepository(MCApiContext mCApiContext)
        {
            _context = mCApiContext;
        }

        public async Task<RefreshToken> Add(RefreshToken token)
        {
            _context.RefreshTokens.Add(token);
            await _context.SaveChangesAsync();
            return token;
        }


        public async Task<RefreshToken> Get(string token)
        {
            return await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == token);
        }

        public async Task Update(RefreshToken token)
        {
           _context.RefreshTokens.Update(token);    
            await _context.SaveChangesAsync();
        }


        private async Task<RefreshToken> Get(Guid UserId)
        {
            return await _context.RefreshTokens.FirstOrDefaultAsync(x => x.UserId == UserId);
        }



        public async Task RevokeByUserId(Guid UserId)
        {
            var token = await Get(UserId);
            _context.RefreshTokens.Remove(token);
            await _context.SaveChangesAsync();
        }

    }
}

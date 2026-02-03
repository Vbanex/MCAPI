using MCAPI.Application.IRepository;
using MCAPI.Core.Models;
using MCAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace MCAPI.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly MCApiContext _context;
     
        public UserRepository(MCApiContext mCApiContext) { 
        _context = mCApiContext;
        }

        public async Task<User> Add(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<User>> GetUserAsync()
        {
           return  await _context.Users.ToListAsync();
        }

        public async Task<User> Get(Guid Id)
        {
            return await _context.Users.FindAsync(Id);
        }

        public async Task<User> Get(User user)
        {
            return await _context.Users.Where(u => u.Email == user.Email).FirstOrDefaultAsync();
        }

        public async Task<bool> ExistAsync(User user)
        {

            return _context.Users.Any(u => u.Email == user.Email);
        
        }

    }
}

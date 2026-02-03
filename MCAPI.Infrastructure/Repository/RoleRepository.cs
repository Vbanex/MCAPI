using MCAPI.Application.IRepository;
using MCAPI.Core.Models;
using MCAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Infrastructure.Repository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly MCApiContext _context;

        public RoleRepository( MCApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Role>> GetRoleAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<Role> GetRole(string name)
        {
            return await _context.Roles.Where(x => x.Name == name).FirstOrDefaultAsync();
        }
    }
}

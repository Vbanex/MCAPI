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
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly MCApiContext _context;

        public UserRoleRepository(MCApiContext context) { _context = context; }

        public async Task<UserRole> AddUserRoleAsync(UserRole userRole)
        {
            try {
                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync();
                return userRole;
            }
            catch { throw; }
            
        }


        public async Task<List<String>> GetUserRolesAsync(User user)
        {
            //get roles belonging to the user
            var userRoles = await _context.UserRoles.Where(x => x.UserId == user.Id).ToListAsync();

            //insert the roles in a List
            List<Role> roles = new List<Role>();
            foreach (var role in userRoles)
            {
                var innerRole = await _context.Roles.Where(s => s.Id == role.RoleId).FirstOrDefaultAsync();
                roles.Add(innerRole);
            }

            //transfer the List role to String role and return
            List<String> rolesString = new List<String>();
            foreach (var role in roles) { 
                rolesString.Add(role.Name); 
            }
            return rolesString;
        }
    }

}

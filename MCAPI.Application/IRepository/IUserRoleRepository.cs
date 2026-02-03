using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.IRepository
{
    public interface IUserRoleRepository
    {

        Task<UserRole> AddUserRoleAsync(UserRole userRole);

        Task<List<String>> GetUserRolesAsync(User user);
    }
}

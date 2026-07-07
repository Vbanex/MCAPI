using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.IRepository
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetRoleAsync();


        Task<Role> GetRole(string name);
     
    }
}

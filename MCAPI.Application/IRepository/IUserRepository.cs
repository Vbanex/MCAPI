using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.IRepository
{
    public interface IUserRepository
    {
        Task<User> Add(User user);


        Task<IEnumerable<User>> GetUserAsync();

        Task<User> Get(User user);

        Task<User> Get(Guid Id);

        Task<bool> ExistAsync(User user);


    }
}

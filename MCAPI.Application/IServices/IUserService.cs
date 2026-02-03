using MCAPI.Application.DTOs;
using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.IServices
{
    public interface IUserService
    {
        Task<UserDTO> Add(UserDTO user);


        Task<IEnumerable<UserDTO>> GetUserAsync();


        Task<UserDTO> Get(Guid Id);

        Task<UserDTO> Get(LoginDTO userDTO);
    }
}

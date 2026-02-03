using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace MCAPI.Application.DTOs
{
    public record UserDTO/*(string Firstname, string Lastname, string Email, string Password);*/

    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public RefreshToken RefreshToken { get; set; }
        //[JsonIgnore]
        public string Password { get; set; }
    }

}

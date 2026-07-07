using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MCAPI.Application.DTOs
{
    public class RefreshTokenDTO
    {
        [JsonIgnore]
        public Guid UserId { get; set; }
        public string RefreshToken { get; set; }
    }
}

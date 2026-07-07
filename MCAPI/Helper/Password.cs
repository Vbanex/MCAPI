using MCAPI.Application.DTOs;
using MCAPI.Core.Models;
using Microsoft.AspNetCore.Identity;
namespace MCAPI.Helper
{
    public class Password()
    {
        public static string HashPassword(UserDTO user)
        {
    

            var passwordHasher = new PasswordHasher<object>();
            string hashedPassword = passwordHasher.HashPassword(user, user.Password);
            return hashedPassword;
        }

        public static bool VerifyPassword(LoginDTO user, string hashedPassword)
        {
            bool res = false;    
            try
            {
                var passwordHasher = new PasswordHasher<object>();
                var result = passwordHasher.VerifyHashedPassword(user, hashedPassword, user.Password);
                if (result == PasswordVerificationResult.Success)
                {
                    res = true;
                   
                }
               
            }
           
            catch (Exception ex) { }
            return res;
        }
    }
}

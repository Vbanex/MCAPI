using Microsoft.IdentityModel.Tokens;

namespace MCAPI.Helper
{
    public class Email
    {
        public static bool IsValid(string email)
        {
            return email.Contains("@");
        }
    }
}

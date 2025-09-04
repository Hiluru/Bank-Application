using Microsoft.AspNetCore.Identity;

namespace Bank_Application.Services
{
    public class PasswordService
    {
        private readonly PasswordHasher<string> _hasher = new();
        public string Passwordhasher(string password)
        {
            return _hasher.HashPassword(null, password);
        }
        public bool verifypwd(string hashedPwd, string inputpwd)
        {
            var result = _hasher.VerifyHashedPassword(null, hashedPwd, inputpwd);
                                                                                
            return result == PasswordVerificationResult.Success;
        }
    }
}

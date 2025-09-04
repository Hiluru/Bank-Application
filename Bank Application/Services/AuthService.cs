using Bank_Application.Models.Entities;
using Bank_Application.Repo;

namespace Bank_Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuth _authrepo;
        private readonly PasswordService _passwordService;
        private readonly JwtService _jwt;

        public AuthService(IAuth authrepo, PasswordService passwordService, JwtService jwtService)
        {
            _authrepo = authrepo;
            _passwordService = passwordService;
            _jwt = jwtService;
        }
        public async Task<string> Register(Reg reg)
        {
            var checkUser = await _authrepo.GetUserName(reg.uname);
            if (checkUser != null)
            {
                return "User Already Exists";
            }
            var passchk = _passwordService.Passwordhasher(reg.pass);
            var user = new User
            {
                name = reg.name,
                uname = reg.uname,
                pass = passchk,
                balance = reg.balance,
            };
            await _authrepo.AddUser(user);
            return "Registered successfully";
        }
        
        public async Task<string> Login(login login)
        {
            var user = await _authrepo.GetUserName(login.uname);
            if (user == null)
            {
                return "invalid user";
            }
            if(!_passwordService.verifypwd(user.pass,login.pass))
            {
                return "Invalid password";
            }
            var token=_jwt.GenerateToken(user.uname);
            return token;
        }
        public async Task<string> Deposit(string uname, Transaction transaction)
        {
            var user= await _authrepo.GetUserName(uname);
            if (user == null)
            {
                return "User not found";
            }
            if(!_passwordService.verifypwd(user.pass,transaction.password))
            {
                return "Invalid password";
            }
            if (transaction.deposit < 0)
            {
                return "Invalid amount";
            }
            user.balance += transaction.deposit;
            
            return $"Deposited {transaction.deposit}, new balance: {user.balance}";
        }
        public async Task<string> Withdraw(string uname, Transaction transaction)
        {
            var checkuser = await _authrepo.GetUserName(uname); if (checkuser == null)
            {
                return "User not found";
            }
            if (!_passwordService.verifypwd(checkuser.uname, transaction.password))
            {
                return "Invalid password";
            }
            if (transaction.deposit <= 0)
            {
                return "Invalid Amount";
            }
            if(checkuser.balance < transaction.deposit)
            {
                return "Insufficient balance";
            }
            checkuser.balance -= transaction.deposit;
          
            return $"Debited {transaction.deposit}. New balance: {checkuser.balance}";
        }
        public async Task <User?> GetUser(string uname)
        {
            return await _authrepo.GetUserName(uname) ;
        }
    }
}

using Bank_Application.Models.Entities;

namespace Bank_Application.Services
{
    public interface IAuthService
    {
        Task<string> Register(Reg reg);

        Task<string> Login(login login);

        Task<User?> GetUser(string uname);

        Task<string> Deposit(string uname, Transaction transaction);

        Task<string> Withdraw(string uname, Transaction transaction);
    }
}

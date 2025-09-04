using Bank_Application.Models.Entities;

namespace Bank_Application.Repo
{
    public interface IAuth
    {
        Task<User?> GetUserName(string uname);
        Task AddUser(User user);
        Task Saveuser();
    }
}

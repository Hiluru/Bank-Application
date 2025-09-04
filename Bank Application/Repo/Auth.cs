using Bank_Application.Data;
using Bank_Application.Models.Entities;
using Bank_Application.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Bank_Application.Repo
{
    public class Auth : IAuth
    {
        private readonly AppDbContext _context;
        private readonly PasswordService _passwordService;  

        public Auth(AppDbContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }
        public async Task<User?> GetUserName(string uname)
        {
            return await _context.users.FirstOrDefaultAsync(u => u.uname == uname);

        }
        public async Task AddUser(User user)
        {
             await _context.AddAsync(user);   
        }
        public async Task Saveuser()
        {
            await _context.SaveChangesAsync();  
        }

    }
}

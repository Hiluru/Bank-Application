using Bank_Application.Data;
using Bank_Application.Models.Entities;
using Bank_Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Bank_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;
        private readonly PasswordService _pwdservice;
        private readonly IAuthService _authservice;

        public AuthController(AppDbContext context, JwtService jwtService, PasswordService pwdservice, IAuthService authservice)
        {
            _context = context;
            _jwtService = jwtService;
            _pwdservice = pwdservice;
            _authservice = authservice;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] Reg reg)
        {
           var data= await _authservice.Register(reg);
            if (data == "User already exists")
                return BadRequest(data);
            return Ok(data);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(login login)
        {
           var token = await _authservice.Login(login);
            if(token =="invalid user") 
                return BadRequest(token);
            return Ok(new { token });
        }
        [Authorize]
        [HttpGet("userdata")]
        public async Task<IActionResult> userdata()
        {
            var uname = User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(uname))
            {
                return BadRequest("user not found");
            }
            var udata = await _authservice.GetUser(uname);
            if (udata == null)
            {
                return NotFound("user not found");
            }
            return Ok(new { message = $"welcome {udata.name}" });
        }

        [HttpPost("deposit")]

        public async Task<IActionResult> deposit([FromBody] Transaction transation)
        {
            var user = User.Identity?.Name;

            if (string.IsNullOrEmpty(user))
            {
                return Unauthorized("user not login");
            }

            var udata =await _authservice.Deposit(user,transation);
            _context.SaveChanges();
            return Ok(new { message = udata });
        }

        [HttpPost("withdraw")]

        public async Task<IActionResult> withdraw([FromBody] Transaction transaction)
        {
            var user = User.Identity?.Name;

            if (string.IsNullOrEmpty(user))
            {
                return Unauthorized("user not login");
            }

            var udata = await _authservice.Withdraw(user, transaction);

            _context.SaveChanges();
            return Ok(new { message = udata });
        }
        [Authorize]
        [HttpGet("balance")]

        public async Task<IActionResult> showbalance()
        {
            var user = User.Identity?.Name;

            if (string.IsNullOrEmpty(user))
            {
                return Unauthorized("user not login");
            }

            var udata =await _authservice.GetUser(user);

            if (udata == null)
            {
                return NotFound("user not found");
            }
            return Ok(new { message = $"Your balance: {udata.balance}" });
        }
    }
}

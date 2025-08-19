using DebtRecoveryUserPlatform.Data;
using DebtRecoveryUserPlatform.Models;
using DebtRecoveryUserPlatform.Models.Interfaces;
using DebtRecoveryUserPlatform.Models.Role;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Controllers
{
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly SignInManager<UserAdministration> signInManager;

        private string CreateToken(UserAdministration user)
        {
            return string.Empty; //token;
        }

        public UserManager<UserAdministration> UserManager { get; }
        public RoleManager<Role> RoleManager { get; }

        private readonly ITokenService _tokenService;

        public UserController(ILogger<UserController> logger, UserManager<UserAdministration> userManager, SignInManager<UserAdministration> signInManager, RoleManager<Role> roleManager, DBContext dbContext, ITokenService tokenService)
        {
            _logger = logger;
            UserManager = userManager;
            this.signInManager = signInManager;
            RoleManager = roleManager;
            _tokenService = tokenService;
        }

        public IActionResult GetUsers()
        {
            var Users = new List<UserAdministration>();

            foreach (var user in UserManager.Users)
            {
                Users.Add(user);                
            }

            return new OkObjectResult(Users);
        }

        public IActionResult Get()
        {
            var Users = new List<UserAdministration>();

            foreach (var user in UserManager.Users)
            {
                Users.Add(user);
            }

            return new OkObjectResult(Users);
        }

        [HttpGet()]
        public IActionResult getSingle(Guid user)
        {
            var User = UserManager.Users.Where(w=> w.Id == user).FirstOrDefault();

            return new OkObjectResult(User);
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] UserAdministration userObject)
        {
            var result = await UserManager.CreateAsync(userObject, userObject.Password);

            if (result.Succeeded)
            {
                return new OkObjectResult(userObject);
            }

            return new BadRequestObjectResult(result);
        }

        public async Task<ActionResult<UserAdministration>> Login([FromBody] UserAdministration userObject)
        {
            var result = await signInManager.PasswordSignInAsync(userObject.UserName, userObject.Password, false, false);

            if (result.Succeeded)
            {
                var user = await UserManager.FindByNameAsync(userObject.UserName);
                user.Token = _tokenService.CreateToken(userObject);
                
                return new OkObjectResult(user);
            }

            return new BadRequestResult();
        }

        [HttpGet()]
        public async Task<ActionResult<string>> ValidateToken(string token)
        {
            var result = _tokenService.ValidateToken(token);
            if (result == null)
            {
                return new NoContentResult();
            }
            else
            {
                return new OkObjectResult(result);
            }
        }
    }
}

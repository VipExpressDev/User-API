using DebtRecoveryUserPlatform.Data;
using DebtRecoveryUserPlatform.Models;
using DebtRecoveryUserPlatform.Models.Interfaces;
using DebtRecoveryUserPlatform.Models.Role;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Controllers
{
    public class RoleController : Controller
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

        public RoleController(ILogger<UserController> logger, UserManager<UserAdministration> userManager, SignInManager<UserAdministration> signInManager, RoleManager<Role> roleManager, DBContext dbContext, ITokenService tokenService)
        {
            _logger = logger;
            UserManager = userManager;
            this.signInManager = signInManager;
            RoleManager = roleManager;
            _tokenService = tokenService;
        }

        public IActionResult Get()
        {
            var roles = RoleManager.Roles.ToList();
            return new OkObjectResult(roles);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] Role roleObject)
        {
            IdentityResult result = await RoleManager.CreateAsync(roleObject);

            if (result.Succeeded)
            {
                return new OkObjectResult(roleObject);
            }

            return new BadRequestObjectResult(result.Errors);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRole([FromBody] UsersToRole roleObject)
        {
            var role = await RoleManager.FindByIdAsync(roleObject.roleId);

            IdentityResult result = await RoleManager.DeleteAsync(role);

            if (result.Succeeded)
            {
                return new OkObjectResult(role);
            }

            return new BadRequestResult();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRole([FromBody] UpdateRole roleObject)
        {
            var role = await RoleManager.FindByIdAsync(roleObject.Id);

            if (role == null)
            {
                return new NoContentResult();
            }
            else
            {
                role.Name = roleObject.RoleName;
                role.level = roleObject.level;
                role.Title = roleObject.Title;
                role.Icon = roleObject.Icon;
                role.Route = roleObject.Route;
                role.Parent = roleObject.Parent;
            }

            var result = await RoleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                return new OkObjectResult(result);
            }

            return new BadRequestResult();
        }

        [HttpPost]
        public async Task<IActionResult> GetUsersInRole([FromBody] UsersToRole roleId)
        {
            var role = await RoleManager.FindByIdAsync(roleId.roleId);

            if (role == null)
            {
                return new NoContentResult();
            }

            var UserRoles = new List<UserRole>();

            var users = new List<UserAdministration>();

            foreach (var user in UserManager.Users)
            {
                users.Add(user);
            }

            for (int i = 0; i < users.Count(); i++)
            {
                var user = await UserManager.FindByIdAsync(users[i].Id.ToString());

                var UserRole = new UserRole
                {
                    Id = user.Id.ToString(),
                    Username = user.UserName
                };

                if ((await UserManager.IsInRoleAsync(user, role.Name)))
                {
                    UserRoles.Add(UserRole);
                }
            }

            return new OkObjectResult(UserRoles);
        }

        [HttpGet()]
        public async Task<IActionResult> getSingle(Guid user)
        {
            UserAdministration User = await UserManager.FindByIdAsync(user.ToString());

            List<string> userRoles = (List<string>)(await UserManager.GetRolesAsync(User));
            List<Role> roleList = new List<Role>();
            foreach (string item in userRoles)
            {
                roleList.Add( await RoleManager.FindByNameAsync(item));
            }

            return new OkObjectResult(roleList);
        }

        [HttpPost]
        public async Task<IActionResult> AddUsersToRole([FromBody] UsersToRole roleUser)
        {
            var role = await RoleManager.FindByIdAsync(roleUser.roleId);

            if (role == null)
            {
                return new NoContentResult();
            }

            for (int i = 0; i < roleUser.userList.Count(); i++)
            {
                var user = await UserManager.FindByIdAsync(roleUser.userList[i]);

                if (user != null)
                {
                    IdentityResult result = await UserManager.AddToRoleAsync(user, role.Name);

                    if (result.Succeeded)
                    {
                        return new OkResult();
                    }
                }
            }

            return new OkResult();
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUsersFromRole([FromBody] UsersToRole roleUser)
        {
            var role = await RoleManager.FindByIdAsync(roleUser.roleId);

            if (role == null)
            {
                return new NoContentResult();
            }

            for (int i = 0; i < roleUser.userList.Count(); i++)
            {
                var user = await UserManager.FindByIdAsync(roleUser.userList[i]);

                if (user != null)
                {
                    IdentityResult result = await UserManager.RemoveFromRoleAsync(user, role.Name);

                    if (result.Succeeded)
                    {
                        return new OkResult();
                    }
                }
            }

            return new OkResult();
        }
    }
}

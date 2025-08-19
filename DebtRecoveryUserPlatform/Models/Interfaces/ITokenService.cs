using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Models.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(UserAdministration user);
        string ValidateToken(string user);
    }
}

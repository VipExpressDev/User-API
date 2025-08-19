using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Models
{
    public class UsersToRole
    {
        public string roleId { get; set; }
        public string[]? userList { get; set; }
    }
}

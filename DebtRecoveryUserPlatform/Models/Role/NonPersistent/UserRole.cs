using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Models
{
    public class UserRole
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public bool IsSelected { get; set; } = false;
    }
}

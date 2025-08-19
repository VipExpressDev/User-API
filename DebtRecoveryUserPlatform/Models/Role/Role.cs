using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Models.Role
{
    public class Role : IdentityRole<Guid>
    {
        public int level { get; set; }
        public Guid System { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
        public string  Route { get; set; }
        public Guid? Parent { get; set; }
    }
}

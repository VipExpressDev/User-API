using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Models
{
    public class UpdateRole
    {
        public UpdateRole()
        {
            Users = new List<string>();
        }

        public string Id { get; set; }
        public string RoleName { get; set; }
        public int level { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Route { get; set; }
        public Guid? Parent { get; set; }
        public List<string> Users { get; set; }
    }
}

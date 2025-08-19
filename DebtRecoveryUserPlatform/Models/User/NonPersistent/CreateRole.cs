using System;

namespace DebtRecoveryUserPlatform.Models
{
    public class CreateRole
    {
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Route { get; set; }
        public string Title { get; set; }
        public Guid? Parent { get; set; }
        public int Level { get; set; }
        public Guid Systems { get; set; }
    }
}

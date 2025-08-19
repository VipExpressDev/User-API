using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Models
{
    public class UserAdministration : IdentityUser<Guid>
    {
        public string PersonnelCode { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Region { get; set; }
        
        [NotMapped]
        public string Fullname { 
            get 
            {
                return Name + ' ' + Surname;
            } 
        }

        [NotMapped]
        public string Password { get; set; }
        [NotMapped]
        public string Token { get; set; }
    }
}
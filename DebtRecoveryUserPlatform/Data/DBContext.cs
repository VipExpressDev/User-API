using DebtRecoveryUserPlatform.Models;
using DebtRecoveryUserPlatform.Models.Role;
using DebtRecoveryUserPlatform.Models.Systems;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DebtRecoveryUserPlatform.Data
{
    public class DBContext : IdentityDbContext<UserAdministration, Role, Guid>
    {
        public DBContext(DbContextOptions<DBContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

        public DbSet<Systems> Systems { get; set; }

        public override int SaveChanges()
        {
            return base.SaveChanges();
        }
    }
}

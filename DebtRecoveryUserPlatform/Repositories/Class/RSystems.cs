using DebtRecoveryUserPlatform.Data;
using DebtRecoveryUserPlatform.Models.Systems;
using LeadsModuleAPI.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DebtRecoveryUserPlatform.Repositories.Class
{
    public class RSystems : RepositoryInterface<Systems>
    {
        private readonly DBContext _dbContext;

        public RSystems(DBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Create(Systems item)
        {
            _dbContext.Add(item);
            Save();
        }

        public void Delete(Guid ID)
        {
            var Systems = _dbContext.Systems.Find(ID);
            _dbContext.Systems.Remove(Systems);
            Save();
        }

        public Systems Get(Guid ID)
        {
            Systems SelectedSystems = _dbContext.Systems.SingleOrDefault(x => x.ID == ID);
            return SelectedSystems;
        }

        public List<Systems> GetAll()
        {
            List<Systems> SystemsList = _dbContext.Systems.ToList();
            return SystemsList;
        }

        public void Save()
        {
            _dbContext.SaveChanges();
        }

        public void Update(Systems item)
        {
            _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            Save();
        }
    }
}

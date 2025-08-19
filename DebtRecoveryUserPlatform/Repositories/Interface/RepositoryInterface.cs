using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeadsModuleAPI.Repository.Interface
{
    public interface RepositoryInterface<TEntity> where TEntity : class
    {
        List<TEntity> GetAll();
        TEntity Get(Guid item);
        void Create(TEntity item);
        void Delete(Guid item);
        void Update(TEntity item);
        void Save();

        #region To-Do
        //void CreateMultiple(IEnumerable<TEntity> items);
        //void DeleteMultiple(IEnumerable<TEntity> items);
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Interfaces
{
    public interface IGenericRepository<Entity> where Entity : class
    {
        Task<Entity> GetByIdAsync(int id);
        Task<IEnumerable<Entity>> GetAllAsync();
        Task<Entity> AddAsync(Entity entity);
        Task<bool> UpdateAsync(Entity entity);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<Entity>> FindAsync(Expression<Func<Entity, bool>> predicate);
        Task<Entity> FirstOrDefaultAsync(Expression<Func<Entity, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<Entity, bool>> predicate);

        Task<IEnumerable<Entity>> GetActiveAsync();
        Task<bool> SetActiveStateAsync(int id, bool activeState);

        Task<IEnumerable<Entity>> GetAllWithIncludesAsync(params Expression<Func<Entity, object>>[] includes);
        Task<Entity> GetByIdWithIncludesAsync(int id, params Expression<Func<Entity, object>>[] includes);

        Task<(IEnumerable<Entity> Items, int TotalCount)> GetPageAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<Entity, bool>> filter = null,
            Func<IQueryable<Entity>, IOrderedQueryable<Entity>> orderBy = null);

        Task<bool> CanBeDeletedAsync(int id);
        Task<bool> HasRelatedEntitiesAsync(int id);
    }
}

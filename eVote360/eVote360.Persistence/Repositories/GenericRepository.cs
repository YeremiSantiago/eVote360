using eVote360.Domain.Interfaces;
using eVote360.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace eVote360.Persistence.Repositories
{
    public class GenericRepository<Entity> : IGenericRepository<Entity> where Entity : class
    {
        private readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Entity> AddAsync(Entity entity)
        {
            await _context.Set<Entity>().AddAsync(entity);
            try
            {
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                throw new Exception($"Error al guardar entidad {typeof(Entity).Name}: {inner}", ex);
            }
        }

        public async Task<bool> CanBeDeletedAsync(int id)
        {
            return !await HasRelatedEntitiesAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if(entity == null)
                return false;
            _context.Set<Entity>().Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistsAsync(Expression<Func<Entity, bool>> predicate)
        {
            return await _context.Set<Entity>().AnyAsync(predicate);
        }

        public async Task<IEnumerable<Entity>> FindAsync(Expression<Func<Entity, bool>> predicate)
        {
            return await _context.Set<Entity>().Where(predicate).ToListAsync();
        }

        public async Task<Entity> FirstOrDefaultAsync(Expression<Func<Entity, bool>> predicate)
        {
            return await _context.Set<Entity>().FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<Entity>> GetActiveAsync()
        {
           
            try
            {
                return await _context.Set<Entity>()
                    .Where(e => EF.Property<bool>(e, "ActiveState") == true)
                    .ToListAsync();
            }
            catch (Exception)
            {
                
                return await GetAllAsync();
            }
        }

        public async Task<IEnumerable<Entity>> GetAllAsync()
        {
            return await _context.Set<Entity>().ToListAsync();
        }

        public async Task<IEnumerable<Entity>> GetAllWithIncludesAsync(params Expression<Func<Entity, object>>[] includes)
        {
            IQueryable<Entity> query = _context.Set<Entity>();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.ToListAsync();
        }

        public async Task<Entity> GetByIdAsync(int id)
        {
            return await _context.Set<Entity>().FindAsync(id);
        }

        public async Task<Entity> GetByIdWithIncludesAsync(int id, params Expression<Func<Entity, object>>[] includes)
        {
            
            try
            {
                IQueryable<Entity> query = _context.Set<Entity>()
                    .Where(e => EF.Property<int>(e, "Id") == id);

                foreach (var include in includes)
                {
                    query = query.Include(include);
                }

                return await query.FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                
                var entity = await GetByIdAsync(id);
                if (entity == null) return null;

                
                return entity;
            }
        }

        public async Task<(IEnumerable<Entity> Items, int TotalCount)> GetPageAsync(int pageNumber, int pageSize, Expression<Func<Entity, bool>> filter = null, Func<IQueryable<Entity>, IOrderedQueryable<Entity>> orderBy = null)
        {
            IQueryable<Entity> query = _context.Set<Entity>();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            var totalCount = await query.CountAsync();

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            var items = await query.Skip((pageNumber - 1) * pageSize)
                                  .Take(pageSize)
                                  .ToListAsync();

            return (items, totalCount);
        }

        public async Task<bool> HasRelatedEntitiesAsync(int id)
        {
            
            try
            {
                var entity = await GetByIdAsync(id);
                if (entity == null)
                    return false;

                
                var navProperties = typeof(Entity).GetProperties()
                    .Where(p => p.PropertyType != null && 
                               p.PropertyType.IsGenericType &&
                               (typeof(IEnumerable).IsAssignableFrom(p.PropertyType) && 
                                p.PropertyType != typeof(string)));

                foreach (var prop in navProperties)
                {
                    var value = prop.GetValue(entity);
                    if (value is IEnumerable collection && collection.GetEnumerator().MoveNext())
                    {
                        return true;  
                    }
                }

                return false;  
            }
            catch (Exception)
            {
                
                return false;
            }
        }

        public async Task<bool> SetActiveStateAsync(int id, bool activeState)
        {
            
            try
            {
                var entity = await GetByIdAsync(id);
                if (entity == null)
                    return false;

                
                var property = typeof(Entity).GetProperty("ActiveState");
                if (property == null)
                    return false;

                property.SetValue(entity, activeState);
                return await UpdateAsync(entity);
            }
            catch (Exception)
            {
                
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Entity entity)
        {
            _context.Set<Entity>().Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}

using CleanTeeth.Application.Contracts.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Persistence.Repositories
{
    public class Repository<T>(CleanTeethDbContext context) : IRepository<T> where T : class
    {
        private readonly CleanTeethDbContext context = context;
        private readonly DbSet<T> dbSet = context.Set<T>();

        public Task<T> Add(T entity)
        {
            dbSet.Add(entity);
            return Task.FromResult(entity);
        }

        public Task Delete(T entity)
        {
            dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await dbSet.ToListAsync();
        }

        public async Task<T?> GetById(Guid id)
        {
            return await dbSet.FindAsync(id);
        }

        public Task Update(T entity)
        {
            dbSet.Update(entity);
            return Task.FromResult(entity);
        }
        public async Task<int> GetTotalAmountOfRecords()
        {
            return await dbSet.CountAsync();
        }
    }
}

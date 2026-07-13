using CleanTeeth.Application.Contracts.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Persistence.UnitsOfWork
{
    public class UnitOfWorkEFCore(CleanTeethDbContext context) : IUnitOfWork
    {
        private readonly CleanTeethDbContext context = context;

        public async Task Commit()
        {
            await context.SaveChangesAsync();
        }

        public Task RollBack()
        {
            return Task.CompletedTask;
        }
    }
}

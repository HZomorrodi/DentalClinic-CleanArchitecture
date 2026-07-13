using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        Task Commit();
        Task RollBack();
    }
}

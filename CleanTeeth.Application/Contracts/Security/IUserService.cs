using CleanTeeth.Application.Contracts.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Contracts.Security
{
    public interface IUserService  
    {
        public string GetUserId();
    }
}

using CleanTeeth.Security.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Security
{
    public class CleanTeethSecurityDbContext : IdentityDbContext<User>
    {
        public CleanTeethSecurityDbContext(DbContextOptions<CleanTeethSecurityDbContext> options) : base(options)
        {
        }

        protected CleanTeethSecurityDbContext()
        {
        }
    }
}

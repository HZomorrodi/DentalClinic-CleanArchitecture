using CleanTeeth.Application.Contracts.Security;
using CleanTeeth.Security.Model;
using CleanTeeth.Security.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Security
{
    public static class RegisterSecurityServices
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services)
        {
            services.AddAuthentication(IdentityConstants.BearerScheme).
                AddBearerToken(IdentityConstants.BearerScheme);
            services.AddAuthorizationBuilder()
                .AddPolicy("isadmin", policy => policy.RequireClaim("isadmin"));
            services.AddDbContext<CleanTeethSecurityDbContext>(options =>
            options.UseSqlServer("name=CleanTeethConnectionString"));
            services.AddIdentityCore<User>()
    .AddRoles<IdentityRole>()  // This registers RoleManager<IdentityRole>
    .AddEntityFrameworkStores<CleanTeethSecurityDbContext>()
    .AddApiEndpoints();

            services.AddScoped<IUserClaimsPrincipalFactory<User>, CustomUserClaimsPrincipalFactory>();
            services.AddTransient<IUserService, UserService>();
            //services.AddHttpContextAccessor();
            return services;
        }
    }
}

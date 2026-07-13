using CleanTeeth.Application.Contracts.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace CleanTeeth.Security.Service
{
    public class UserService(IHttpContextAccessor httpContextAccessor) : IUserService
    {
        private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;

        public string GetUserId()
        {
            return httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }
    }
}

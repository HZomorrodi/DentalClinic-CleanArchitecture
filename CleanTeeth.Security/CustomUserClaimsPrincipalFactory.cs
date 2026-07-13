using System;
using System.Collections.Generic;
using System.Text;
using CleanTeeth.Application.Contracts.Security;
using CleanTeeth.Security.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Threading.Tasks;
namespace CleanTeeth.Security;



public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<User, IdentityRole>
{
    private readonly IUserService _userService;

    // ✅ This constructor takes 3 parameters - matches the generic factory
    public CustomUserClaimsPrincipalFactory(
        UserManager<User> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> optionsAccessor,
        IUserService userService)  // Your custom dependency
        : base(userManager, roleManager, optionsAccessor)
    {
        _userService = userService;
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(User user)
    {
        // Generate standard claims (username, roles, etc.)
        var identity = await base.GenerateClaimsAsync(user);

        // Add your custom claims
        //var isAdmin = await _userService.IsUserAdminAsync(user.Id);
        if (true)
        {
            identity.AddClaim(new Claim("isadmin1", "false"));
        }

        return identity;
    }
}

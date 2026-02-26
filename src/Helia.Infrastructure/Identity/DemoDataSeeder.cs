using Helia.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Helia.Domain.Entities;
using Helia.Application.Interfaces;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userService  = sp.GetRequiredService<IUserService>();

        // Roles
        foreach (var r in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(r))
                await roleManager.CreateAsync(new IdentityRole<Guid>(r));
        }

        // 2) Admin + Demo Users
        await EnsureDomainAndIdentityUser(
            userService, userManager,
            firstName: "Admin",
            lastName: "Helia",
            email: "admin@helia.demo",
            password: "Admin123!",
            isAdmin: true
        );

        await EnsureDomainAndIdentityUser(
            userService, userManager,
            firstName: "User",
            lastName: "One",
            email: "user1@helia.demo",
            password: "User123!",
            isAdmin: false
        );

        await EnsureDomainAndIdentityUser(
            userService, userManager,
            firstName: "User",
            lastName: "Two",
            email: "user2@helia.demo",
            password: "User123!",
            isAdmin: false
        );
    }
     private static async Task EnsureDomainAndIdentityUser(
        IUserService userService,
        UserManager<AppUser> userManager,
        string firstName,
        string lastName,
        string email,
        string password,
        bool isAdmin
    )
    {
        // Existiert Identity User schon?
        var appUser = await userManager.FindByEmailAsync(email);

        // Wenn Identity existiert aber kein DomainUserId, willst du evtl. reparieren:
        if (appUser is not null && appUser.DomainUserId is Guid)
            return;

        // Existiert Domain User schon (bei dir gibt es GetUserByEmailAsync)
        var domainUser = await userService.GetUserByEmailAsync(email, CancellationToken.None);

        if (domainUser is null)
        {
            domainUser = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = "",
                IsAktiv = true,
                IsAdmin = isAdmin
            };

            await userService.AddUserAsync(domainUser, CancellationToken.None);
        }

        // Wenn Identity noch fehlt: erstellen über deine zentrale Methode
        if (appUser is null)
        {
            await userService.CreateIdentityForUserAsync(
                domainUser.Id,
                email,
                password,
                isAdmin,
                CancellationToken.None
            );
            return;
        }

        // Identity existiert, aber DomainUserId fehlt -> fixen
        appUser.DomainUserId = domainUser.Id;
        await userManager.UpdateAsync(appUser);
    }
}
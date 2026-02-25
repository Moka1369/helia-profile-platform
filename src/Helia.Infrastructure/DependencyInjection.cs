using Helia.Application.Interfaces;
using Helia.Infrastructure.Persistence;
using Helia.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Helia.Infrastructure.Identity;


namespace Helia.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {

        // DbContext registrieren
        var db = configuration.GetConnectionString("HeliaDB");

        //AppDbContext : Hier werden die Datenbankverbindungen und -operationen für die Anwendungsdaten (z.B. Users, Pictures) verwaltet.
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(db)
        );
        //IdentityDbContext : Hier werden die Datenbankverbindungen und -operationen für die Identitäts- und Authentifizierungsdaten (z.B. User, Rollen) verwaltet.
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseSqlite(db)
        );


        // // Identity DbContext registrieren
        // services.AddDbContext<HeliaIdentityDbContext>(opt =>
        //     opt.UseSqlite(configuration.GetConnectionString("HeliaIdentityDb")));

        services
            .AddIdentityCore<AppUser>(opt =>
            {
                opt.Password.RequireDigit = false;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequiredLength = 1;
                opt.Password.RequireLowercase = false;
                opt.Password.RequireUppercase = false;
                opt.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<IdentityDbContext>()
            .AddSignInManager<SignInManager<AppUser>>()
            .AddDefaultTokenProviders();

        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();

        services.AddAuthorization();
        services.AddCascadingAuthenticationState();

        // Services registrieren

        services.AddScoped<IUserService, UserService>(); // eine Instanz pro Request

        // Weitere Services registrieren

        return services;
    }
}

/* Die Klasse DependencyInjection.cs im Helia.Infrastructure projekt
(und später auch im Helia.Application-Projekt) ist ein Best-Practice-Ansatz in der Clean Architecture,
 um alle Service-Registrierungen ordentlich zu kapseln und den Program.cs sauber zu halten. */

using FluentValidation;
using FluentValidation.AspNetCore;
using Helia.Application;
using Helia.Application.Features.Users.Commands.CreateUser;

using Helia.Infrastructure;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;
using Helia.Infrastructure.Identity;
var builder = WebApplication.CreateBuilder(args);

// Logging konfigurieren
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddFile("Logs/helia-log-{Date}.txt"); //✅ Datei-Logging (weiter unten erklärt) 

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor()
.AddHubOptions(o =>
    {
        o.MaximumReceiveMessageSize = 10 * 1024 * 1024; // 10 MB
    });

builder.Services.AddInfrastructure(builder.Configuration); //Extension Method / kein new notwendig
builder.Services.AddApplication(); // Extension Method / kein new notwendig   // enthält MediatR, FluentValidation, AutoMapper
builder.Services.AddFluentValidationAutoValidation();  // ⬅️ wichtig für v12
builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();


builder.Services.AddScoped<Helia.BlazorApp.Services.UserSession>(); //UserSession ist UI-State / Session-State (Navigation, Sidebar, eingeloggt/ausgeloggt)
builder.Services.AddScoped<Helia.Application.Interfaces.IFileStorage, Helia.BlazorApp.Services.LocalFileStorage>();
// Optional: builder.Services.AddApplication();

var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

await using var scopeSeeder = app.Services.CreateAsyncScope();
await IdentitySeeder.SeedAsync(scopeSeeder.ServiceProvider);

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    async Task EnsureRole(string name)
    {
        if (!await roleManager.RoleExistsAsync(name))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>(name));
        }
    }
    await EnsureRole("Admin");
    await EnsureRole("User");
}

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/auth/login", async (HttpContext http,
    SignInManager<AppUser> signInManager,
    UserManager<AppUser> userManager) =>
{
    var form = await http.Request.ReadFormAsync();
    var email = form["Email"].ToString();
    var password = form["Password"].ToString();
    var remember = form["RememberMe"].ToString() == "on";

    var result = await signInManager.PasswordSignInAsync(email, password, remember, lockoutOnFailure: false);

    if (!result.Succeeded)
        return Results.Redirect("/login?error=invalid");

    var appUser = await userManager.FindByEmailAsync(email);

    // Admin → Admin Panel
    if (appUser is not null && await userManager.IsInRoleAsync(appUser, "Admin"))
        return Results.Redirect("/admin/users");

    // User → Domain Profil
    if (appUser?.DomainUserId is Guid domainUserId)
        return Results.Redirect($"/u/{domainUserId}");

    return Results.Redirect("/");
});

app.MapGet("/logout", async (SignInManager<AppUser> signInManager, HttpContext http) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/");
});


app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

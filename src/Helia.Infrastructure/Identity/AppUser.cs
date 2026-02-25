using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Identity;
using System;
namespace Helia.Infrastructure.Identity;

public class AppUser : IdentityUser<Guid>
{
    public Guid? DomainUserId { get; set; } // Verknüpfung zum Domain User (optional)

}
// AppUser ist Teil der Identity-Schicht, die für Authentifizierung und Autorisierung zuständig ist.
// AppUser kennt DomainUser
// DomainUser kennt AppUser nicht

// Security weiß, wer Business ist.
// Business weiß nichts von Security.
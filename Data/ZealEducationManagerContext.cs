using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ZealEducationManagerContext(DbContextOptions<ZealEducationManagerContext> options) : IdentityDbContext<ZealEducationManager.Data.ApplicationUser>(options)
{
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Bloggie.Web.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        // DbContextOptions<Insert DbContext class here> options is needed if you have multiple DbContexts
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        // this method is needed in newer versions of asp.net to prevent errors
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var superAdminRoleId = "53345047-72b0-4bf6-852d-600e1751a596";
            var adminRoleId = "22946792-6c0f-47e9-85a9-10352cec3a6d";
            var userRoleId = "29eed5d8-bc4f-4b65-9841-27d4f8e1cb60";

            // Seed the login roles (User, Admin, and Super Admin)
            var roles = new List<IdentityRole>{
                new IdentityRole()
                {
                    Name = "SuperAdmin",
                    NormalizedName = "SuperAdmin",
                    Id = superAdminRoleId,
                    ConcurrencyStamp = superAdminRoleId
                },

                new IdentityRole()
                {
                    Name = "Admin",
                    NormalizedName = "Admin",
                    Id = adminRoleId,
                    ConcurrencyStamp = adminRoleId
                },

                new IdentityRole()
                {
                    Name = "User",
                    NormalizedName = "User",
                    Id = userRoleId,
                    ConcurrencyStamp = userRoleId
                },

            };
            builder.Entity<IdentityRole>().HasData(roles);

            // Seed Super Admin User
            var superAdminId = "9319ee67-73fc-4478-b417-ecb7c6391bcd";
            var superAdminUser = new IdentityUser()
            {
                Id = superAdminId,
                UserName = "superadmin@bloggie.com",
                Email = "superadmin@bloggie.com",
                NormalizedEmail = "superadmin@bloggie.com".ToUpper(),
                NormalizedUserName = "superadmin@bloggie.com".ToUpper(),
            };

            superAdminUser.PasswordHash = new PasswordHasher<IdentityUser>()
                .HashPassword(superAdminUser, "superadmin123");

            builder.Entity<IdentityUser>().HasData(superAdminUser);

            // Add all Roles to Super Admin user
            var superAdminRoles = new List<IdentityUserRole<string>>(){

                new IdentityUserRole<string>
                {
                    RoleId = superAdminRoleId, 
                    UserId = superAdminId,
                },

                new IdentityUserRole<string>
                {
                    RoleId = adminRoleId,
                    UserId = superAdminId,
                },

                new IdentityUserRole<string>
                {
                    RoleId = userRoleId,
                    UserId = superAdminId,
                },

            };

            builder.Entity<IdentityUserRole<string>>().HasData(superAdminRoles);
        }
        
    }
}

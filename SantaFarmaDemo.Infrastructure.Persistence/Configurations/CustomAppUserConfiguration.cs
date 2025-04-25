using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarma.Architecture.Infrastructure.Persistence.Configurations;

namespace SantaFarmaDemo.Infrastructure.Persistence.Configurations
{
    public class CustomAppUserConfiguration : AppUserConfiguration
    {
        public override void Configure(EntityTypeBuilder<AppUser> builder)
        {
            base.Configure(builder);

            var admin = new AppUser
            {
                Id = Guid.Parse("037FFD4D-E033-4220-B044-C4C6EDDAD883"),
                UserName = "atazegul@santafarma.com.tr",
                NormalizedUserName = "ATAZEGUL@SANTAFARMA.COM.TR",
                Email = "atazegul@santafarma.com.tr",
                NormalizedEmail = "ATAZEGUL@SANTAFARMA.COM.TR",
                RegistrationNumber = 103100,
                PhoneNumber = "",
                PhoneNumberConfirmed = true,
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                CreatedDate = DateTime.Now,
                CreatedIp = "::1",
                IsLDAP = false,
            };
            admin.PasswordHash = CreatePasswordHash(admin, "123456");
            builder.HasData(admin);
        }

        private string CreatePasswordHash(AppUser user, string password)
        {
            var passwordHasher = new PasswordHasher<AppUser>();
            return passwordHasher.HashPassword(user, password);
        }
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TheTalkingHand.Models;

namespace TheTalkingHand.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            // 1. Seed Roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Default Administrator
            const string adminEmail = "admin@talkinghand.local";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin@12345!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // 3. Seed Initial Supported Gestures (matching ML model output classes)
            if (!await context.GestureClasses.AnyAsync())
            {
                var initialGestures = new List<GestureClass>
                {
                    new() { GestureName = "HELLO", Meaning = "Hello", Description = "Open palm facing outward with all five fingers extended.", IsActive = true },
                    new() { GestureName = "THANK_YOU", Meaning = "Thank you", Description = "Flat hand extended forward from the chin level.", IsActive = true },
                    new() { GestureName = "YES", Meaning = "Yes", Description = "Closed fist with thumb resting over curled fingers.", IsActive = true },
                    new() { GestureName = "NO", Meaning = "No", Description = "Index and middle fingers extended together, thumb touching fingertips.", IsActive = true },
                    new() { GestureName = "HELP", Meaning = "I need help", Description = "Thumbs-up gesture raised steadily in front of torso.", IsActive = true },
                    new() { GestureName = "I_LOVE_YOU", Meaning = "I love you", Description = "Thumb, index finger, and pinky extended; middle and ring fingers curled.", IsActive = true }
                };

                context.GestureClasses.AddRange(initialGestures);
                await context.SaveChangesAsync();
            }
        }
    }
}
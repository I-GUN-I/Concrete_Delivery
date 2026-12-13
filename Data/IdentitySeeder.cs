using Microsoft.AspNetCore.Identity;
namespace Concrete_Delivery.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Trucker", "Dispatcher" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(role));
                }
            }

            // Create Admin
            await CreateUser(
                userManager,
                "Admin@example.com",
                "Admin@123456",
                "Admin");

            // Create Dispatcher
            await CreateUser(
                userManager,
                "Dispatcher@example.com",
                "Dispatcher@123456",
                "Dispatcher");

            // Create Trucker
            await CreateUser(
                userManager,
                "Trucker@example.com",
                "Trucker@123456",
                "Trucker");
        }


        private static async Task CreateUser(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    user, password);

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                var result = await userManager.AddToRoleAsync(
                    user, role);

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}

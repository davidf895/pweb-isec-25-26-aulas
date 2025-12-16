using Microsoft.AspNetCore.Identity;

namespace GestaoLoja2.Data
{
    public static class Inicializacao
    {
        public static async Task CriaDadosIniciais(UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager)
        {
            //adicionar default roles
            string[] roles = ["Admin", "Gestor", "Cliente"];

            foreach (var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    IdentityRole roleRole = new IdentityRole(role);
                    await roleManager.CreateAsync(roleRole);
                }
            }

            //Adicionar Default User - Admin
            var defaultUser = new ApplicationUser
            {
                UserName = "admin@localhost.com",
                Email = "admin@localhost.com",
                Nome = "Administrador",
                Apelido = "Local",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };
            if (userManager.Users.All(u => u.Id != defaultUser.Id)) {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defaultUser, "Is3C..00");
                    await userManager.AddToRoleAsync(defaultUser, "Admin");
                }
            }

            var xpto = await userManager.FindByEmailAsync("admin@localhost.com");
            if (xpto != null)
            {
                //await userManager.CreateAsync(xpto, "Is3C..00");
                await userManager.AddToRoleAsync(xpto, "Admin");
            }
            
        }
    }
}

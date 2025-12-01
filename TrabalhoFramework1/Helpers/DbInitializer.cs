using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using TrabalhoFramework1.Models;

namespace TrabalhoFramework1.Helpers
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<UsuarioBase>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roleNames = { "Funcionario", "Cliente" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var adminUser = new Funcionario
            {
                UserName = "admin@gmail.com",
                Email = "admin@gmail.com",
                Nome = "Admin Teste",
                Cargo = "Gerente de Sistema",
                EmailCorporativo = "admin@gmail.com",
                DataAdmissao = System.DateTime.Now,
                Endereco = "Endereço Teste"
            };

            var user = await userManager.FindByEmailAsync(adminUser.Email);

            if (user == null)
            {
                var result = await userManager.CreateAsync(adminUser, "Senha123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Funcionario");
                }
            }
        }
    }
}
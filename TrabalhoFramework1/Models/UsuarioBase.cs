using Microsoft.AspNetCore.Identity;
using System;

namespace TrabalhoFramework1.Models
{
    public class UsuarioBase : IdentityUser
    {
        public string Nome { get; set; } = null!;
        public string Endereco { get; set; } = null!;
        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}
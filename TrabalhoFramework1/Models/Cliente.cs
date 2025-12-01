using System.Collections.Generic;

namespace TrabalhoFramework1.Models
{
    public class Cliente : UsuarioBase
    {
        public string TipoCliente { get; set; } = null!;

        public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
        public ICollection<Aluguel> Alugueis { get; set; } = new List<Aluguel>();
    }
}
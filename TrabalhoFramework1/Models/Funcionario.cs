using System;
using System.Collections.Generic;

namespace TrabalhoFramework1.Models
{
    public class Funcionario : UsuarioBase
    {
        public string Cargo { get; set; } = null!;
        public string EmailCorporativo { get; set; } = null!;
        public DateTime DataAdmissao { get; set; }

        public ICollection<Venda> VendasRegistradas { get; set; } = new List<Venda>();
        public ICollection<Aluguel> AlugueisRegistrados { get; set; } = new List<Aluguel>();
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TrabalhoFramework1.Models
{
    public class Venda
    {
        [Key]
        public int IdVenda { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public string FormaPagamento { get; set; } = null!;
        public string TipoVenda { get; set; } = null!;

        public string ClienteId { get; set; } = null!;
        public string? FuncionarioId { get; set; }

        public Cliente Cliente { get; set; } = null!;
        public Funcionario? Funcionario { get; set; }

        public ICollection<ItemVenda> Itens { get; set; } = new List<ItemVenda>();

        public Pagamento Pagamento { get; set; } = null!;
    }
}
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TrabalhoFramework1.Models
{
    public class EquipamentoAlugavel
    {
        [Key]
        public int IdEquipamento { get; set; }
        public string NomeEquipamento { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Especificacoes { get; set; } = null!;
        public string Status { get; set; } = null!;
        public decimal ValorMensal { get; set; }

        public ICollection<Aluguel> HistoricoAlugueis { get; set; } = new List<Aluguel>();
    }
}
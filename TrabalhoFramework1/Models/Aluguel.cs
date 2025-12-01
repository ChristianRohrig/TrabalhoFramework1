using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TrabalhoFramework1.Models
{
    public class Aluguel
    {
        [Key]
        public int IdAluguel { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public DateTime? DataFimReal { get; set; }

        public decimal ValorTotal { get; set; }
        public string Status { get; set; } = null!;
        public string TipoAluguel { get; set; } = null!;

        public string ClienteId { get; set; } = null!;
        public int EquipamentoId { get; set; }
        public string? FuncionarioId { get; set; }

        public Cliente Cliente { get; set; } = null!;
        public EquipamentoAlugavel Equipamento { get; set; } = null!;
        public Funcionario? Funcionario { get; set; }

        public Pagamento Pagamento { get; set; } = null!;
    }
}
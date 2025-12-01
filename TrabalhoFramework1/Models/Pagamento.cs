using System.ComponentModel.DataAnnotations;

namespace TrabalhoFramework1.Models
{
    public class Pagamento
    {
        [Key]
        public int IdPagamento { get; set; }
        public string TipoPagamento { get; set; } = null!;
        public decimal Valor { get; set; }
        public DateTime DataPagamento { get; set; }
        public string Referencia { get; set; } = null!;
        public string Status { get; set; } = null!;

        public int? VendaId { get; set; }
        public int? AluguelId { get; set; }

        public Venda? Venda { get; set; }
        public Aluguel? Aluguel { get; set; }
    }
}
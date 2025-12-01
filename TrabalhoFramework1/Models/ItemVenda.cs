using System.ComponentModel.DataAnnotations;

namespace TrabalhoFramework1.Models
{
    public class ItemVenda
    {
        [Key]
        public int IdItemVenda { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        public int VendaId { get; set; }
        public int ProdutoId { get; set; }

        public Venda Venda { get; set; } = null!;
        public Produto Produto { get; set; } = null!;
    }
}
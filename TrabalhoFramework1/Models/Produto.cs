using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TrabalhoFramework1.Models
{
    public class Produto
    {
        [Key]
        public int IdProduto { get; set; }
        public string Nome { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public string Marca { get; set; } = null!;
        public int QuantidadeEstoque { get; set; }
        public decimal PrecoVenda { get; set; }

        public ICollection<ItemVenda> ItensVenda { get; set; } = new List<ItemVenda>();
    }
}
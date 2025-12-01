using System.ComponentModel.DataAnnotations;

namespace TrabalhoFramework1.Models.ViewModels
{
    public class ItemVendaViewModel
    {
        [Required]
        public int ProdutoId { get; set; }

        [Display(Name = "Produto")]
        public string NomeProduto { get; set; } = string.Empty;

        public decimal PrecoUnitario { get; set; }

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
        public int Quantidade { get; set; }
    }
}
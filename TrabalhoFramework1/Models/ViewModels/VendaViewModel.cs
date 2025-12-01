using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TrabalhoFramework1.Models.ViewModels
{
    public class VendaViewModel
    {
        public int IdVenda { get; set; }

        [Required(ErrorMessage = "O cliente é obrigatório.")]
        [Display(Name = "Cliente")]
        public string ClienteId { get; set; } = string.Empty;

        public string NomeCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
        [Display(Name = "Forma de Pagamento")]
        public string FormaPagamento { get; set; } = string.Empty;

        public List<ItemVendaViewModel> Itens { get; set; } = new List<ItemVendaViewModel>();

        [Display(Name = "Valor Total")]
        public decimal ValorTotal { get; set; }

        public string? FuncionarioId { get; set; }
    }
}
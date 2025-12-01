using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrabalhoFramework1.Models.ViewModels
{

    public class ProdutoViewModel
    {
        public int IdProduto { get; set; }

        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [StringLength(100, ErrorMessage = "O {0} não pode exceder {1} caracteres.")]
        [Display(Name = "Nome do Produto")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [StringLength(50, ErrorMessage = "A {0} não pode exceder {1} caracteres.")]
        [Display(Name = "Categoria")]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [StringLength(50, ErrorMessage = "A {0} não pode exceder {1} caracteres.")]
        [Display(Name = "Marca")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [Range(0, int.MaxValue, ErrorMessage = "A {0} deve ser um número inteiro não negativo.")]
        [Display(Name = "Qtd. em Estoque")]
        public int QuantidadeEstoque { get; set; }

        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [Range(0.01, 999999.99, ErrorMessage = "O {0} deve ser maior que R$ 0,00.")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        [Display(Name = "Preço de Venda")]
        public decimal PrecoVenda { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrabalhoFramework1.Models.ViewModels
{
    public class EquipamentoAlugavelViewModel
    {
        public int IdEquipamento { get; set; }

        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [StringLength(100, ErrorMessage = "O {0} não pode exceder {1} caracteres.")]
        [Display(Name = "Nome do Equipamento")]
        public string NomeEquipamento { get; set; } = string.Empty;

        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [Display(Name = "Tipo (Ex: Servidor, No-break)")]
        public string Tipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "As {0} são obrigatórias.")]
        [Display(Name = "Especificações Técnicas")]
        public string Especificacoes { get; set; } = string.Empty;

        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Disponível";

        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [Range(0.01, 99999.99, ErrorMessage = "O {0} deve ser maior que R$ 0,00.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Valor Mensal")]
        public decimal ValorMensal { get; set; }
    }
}
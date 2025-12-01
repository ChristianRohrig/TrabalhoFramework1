using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TrabalhoFramework1.Models.ViewModels
{
    public class AluguelViewModel
    {
        public int IdAluguel { get; set; }

        [Required(ErrorMessage = "O cliente é obrigatório.")]
        [Display(Name = "Cliente")]
        public string ClienteId { get; set; } = string.Empty;

        [Required(ErrorMessage = "O equipamento é obrigatório.")]
        [Display(Name = "Equipamento")]
        public int EquipamentoId { get; set; }

        [Display(Name = "Nome do Equipamento")]
        public string NomeEquipamento { get; set; } = string.Empty;

        [Display(Name = "Valor Mensal")]
        public decimal ValorMensal { get; set; }

        [Required(ErrorMessage = "A data de início é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Início")]
        public DateTime DataInicio { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "O período de aluguel é obrigatório.")]
        [Range(1, 60, ErrorMessage = "O período deve ser entre 1 e 60 meses.")]
        [Display(Name = "Período (Meses)")]
        public int PeriodoMeses { get; set; }

        [Display(Name = "Data Prevista de Fim")]
        public DateTime DataFimPrevista { get; set; }

        [Display(Name = "Valor Total Estimado")]
        public decimal ValorTotal { get; set; }

        [Required(ErrorMessage = "O status inicial é obrigatório.")]
        public string Status { get; set; } = "Ativo";

        [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
        [Display(Name = "Forma de Pagamento")]
        public string FormaPagamento { get; set; } = string.Empty;

        public string? FuncionarioId { get; set; }
    }
}
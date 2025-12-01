using System;
using System.ComponentModel.DataAnnotations;

namespace TrabalhoFramework1.Models.ViewModels
{
    public class FuncionarioViewModel
    {
        public string Id { get; set; } = string.Empty;


        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "Máximo de 100 caracteres.")]
        [Display(Name = "Nome Completo")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail de login é obrigatório.")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
        [Display(Name = "E-mail de Login")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [Display(Name = "Telefone")]
        public string Telefone { get; set; } = string.Empty;

        [Required(ErrorMessage = "O endereço é obrigatório.")]
        [Display(Name = "Endereço Completo")]
        public string Endereco { get; set; } = string.Empty;


        [Required(ErrorMessage = "O cargo é obrigatório.")]
        [Display(Name = "Cargo")]
        public string Cargo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail corporativo é obrigatório.")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
        [Display(Name = "E-mail Corporativo")]
        public string EmailCorporativo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de admissão é obrigatória.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de Admissão")]
        public DateTime DataAdmissao { get; set; } = DateTime.Now;

        [DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string? Senha { get; set; }
    }
}

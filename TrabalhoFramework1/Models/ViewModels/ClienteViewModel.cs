using System.ComponentModel.DataAnnotations;

namespace TrabalhoFramework1.Models.ViewModels
{
    public class ClienteViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "Máximo de 100 caracteres.")]
        [Display(Name = "Nome Completo")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [Display(Name = "Telefone")]
        public string Telefone { get; set; } = string.Empty;

        [Required(ErrorMessage = "O endereço é obrigatório.")]
        [Display(Name = "Endereço Completo")]
        public string Endereco { get; set; } = string.Empty;

        [Display(Name = "Tipo de Cliente")]
        public string? TipoCliente { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string? Senha { get; set; }
    }
}

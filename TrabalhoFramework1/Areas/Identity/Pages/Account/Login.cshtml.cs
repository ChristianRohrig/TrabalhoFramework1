using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using TrabalhoFramework1.Models; // Importante: Seu modelo customizado

namespace TrabalhoFramework1.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        // CORREÇÃO: Usar UsuarioBase para os serviços injetados
        private readonly UserManager<UsuarioBase> _userManager;
        private readonly SignInManager<UsuarioBase> _signInManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<UsuarioBase> signInManager,
            ILogger<LoginModel> logger,
            UserManager<UsuarioBase> userManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

        public string ReturnUrl { get; set; } = string.Empty;

        [TempData]
        public string ErrorMessage { get; set; } = string.Empty;

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid)
            {
                // Validação Customizada para login por Email
                // 1. Procurar o usuário pelo Email (o valor digitado no formulário)
                var user = await _userManager.FindByEmailAsync(Input.Email);

                if (user != null)
                {
                    // 2. Tentar fazer o login usando o UserName DELE (que é o mesmo que o Email no DbInitializer)
                    var result = await _signInManager.PasswordSignInAsync(
                        user.UserName!,
                        Input.Password,
                        Input.RememberMe,
                        lockoutOnFailure: false);

                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User logged in.");

                        // REDIRECIONAMENTO POR ROLE (US 1)
                        if (await _userManager.IsInRoleAsync(user, "Funcionario"))
                        {
                            return LocalRedirect("/Relatorios"); // Redireciona Funcionário para o Painel CRUD
                        }

                        // Redirecionamento padrão para Clientes ou outros usuários
                        return LocalRedirect(returnUrl);
                    }
                    if (result.RequiresTwoFactor)
                    {
                        return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, Input.RememberMe });
                    }
                    if (result.IsLockedOut)
                    {
                        _logger.LogWarning("User account locked out.");
                        return RedirectToPage("./Lockout");
                    }
                    else
                    {
                        // Se falhou (senha incorreta, etc.), mostra a mensagem
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return Page(); // CRUCIAL: Retorna a página para evitar o erro de 'congelamento'
                    }
                }

                // Se o usuário não for encontrado (user == null)
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                // CRUCIAL: Retorna a página para evitar o erro de 'congelamento'
                return Page();
            }

            // Se a validação do formulário falhar
            return Page();
        }

        // ... (o restante do código)

        [HttpPost]
        public IActionResult OnPostExternalLogin(string provider, string returnUrl = null)
        {
            // ... (código para login externo)
            return Page(); // Manter o retorno Page()
        }

        [AllowAnonymous]
        public async Task<IActionResult> OnGetCallbackAsync(string remoteError = null, string returnUrl = null)
        {
            // ... (código para callback de login externo)
            return Page(); // Manter o retorno Page()
        }
    }
}
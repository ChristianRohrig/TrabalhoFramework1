using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrabalhoFramework1.Data;
using TrabalhoFramework1.Models;
using TrabalhoFramework1.Models.ViewModels;

namespace TrabalhoFramework1.Controllers
{
    [Authorize(Roles = "Funcionario")]
    public class FuncionariosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<UsuarioBase> _userManager;

        public FuncionariosController(ApplicationDbContext context, UserManager<UsuarioBase> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var funcionarios = await _context.Funcionarios.ToListAsync();

            return View(funcionarios);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var funcionario = await _context.Funcionarios.FindAsync(id);

            if (funcionario == null) return NotFound();

            return View(funcionario);
        }

        public IActionResult Create()
        {
            return View(new FuncionarioViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FuncionarioViewModel viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.Senha))
            {
                ModelState.AddModelError("Senha", "A senha é obrigatória para o novo cadastro.");
            }

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(viewModel.Email);
                if (user != null)
                {
                    ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                    return View(viewModel);
                }

                var novoFuncionario = new Funcionario
                {
                    UserName = viewModel.Email,
                    Email = viewModel.Email,
                    Nome = viewModel.Nome,
                    PhoneNumber = viewModel.Telefone,
                    Endereco = viewModel.Endereco,
                    Cargo = viewModel.Cargo,
                    EmailCorporativo = viewModel.EmailCorporativo,
                    DataAdmissao = viewModel.DataAdmissao,
                    EmailConfirmed = true,
                    DataCadastro = DateTime.Now
                };

                var result = await _userManager.CreateAsync(novoFuncionario, viewModel.Senha!);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(novoFuncionario, "Funcionario");
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(viewModel);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario == null) return NotFound();

            var viewModel = new FuncionarioViewModel
            {
                Id = funcionario.Id,
                Nome = funcionario.Nome,
                Email = funcionario.Email!,
                Telefone = funcionario.PhoneNumber!,
                Endereco = funcionario.Endereco,
                Cargo = funcionario.Cargo,
                EmailCorporativo = funcionario.EmailCorporativo,
                DataAdmissao = funcionario.DataAdmissao
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, FuncionarioViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var funcionarioToUpdate = await _context.Funcionarios.FindAsync(id);
                if (funcionarioToUpdate == null) return NotFound();

                try
                {
                    funcionarioToUpdate.Nome = viewModel.Nome;
                    funcionarioToUpdate.Email = viewModel.Email;
                    funcionarioToUpdate.UserName = viewModel.Email;
                    funcionarioToUpdate.PhoneNumber = viewModel.Telefone;
                    funcionarioToUpdate.Endereco = viewModel.Endereco;
                    funcionarioToUpdate.Cargo = viewModel.Cargo;
                    funcionarioToUpdate.EmailCorporativo = viewModel.EmailCorporativo;
                    funcionarioToUpdate.DataAdmissao = viewModel.DataAdmissao;

                    var result = await _userManager.UpdateAsync(funcionarioToUpdate);

                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FuncionarioExists(viewModel.Id)) return NotFound();
                    throw;
                }
            }
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario == null) return NotFound();

            return View(funcionario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);

            if (funcionario != null)
            {
                try
                {
                    var result = await _userManager.DeleteAsync(funcionario);

                    if (!result.Succeeded)
                    {
                        TempData["ErrorMessage"] = "Falha ao excluir o funcionário.";
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorMessage"] = "Não é possível excluir este funcionário, pois ele está vinculado a registros de transações.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool FuncionarioExists(string id)
        {
            return _context.Funcionarios.Any(e => e.Id == id);
        }
    }
}
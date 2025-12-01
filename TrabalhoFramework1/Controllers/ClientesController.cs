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
    public class ClientesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<UsuarioBase> _userManager;

        public ClientesController(ApplicationDbContext context, UserManager<UsuarioBase> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return View(clientes);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        public IActionResult Create()
        {
            return View(new ClienteViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteViewModel viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.Senha))
            {
                ModelState.AddModelError("Senha", "A senha é obrigatória.");
            }

            if (!ModelState.IsValid)
                return View(viewModel);

            var user = await _userManager.FindByEmailAsync(viewModel.Email);
            if (user != null)
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                return View(viewModel);
            }

            var novoCliente = new Cliente
            {
                UserName = viewModel.Email,
                Email = viewModel.Email,
                NormalizedUserName = viewModel.Email.ToUpper(),
                NormalizedEmail = viewModel.Email.ToUpper(),
                Nome = viewModel.Nome,
                PhoneNumber = viewModel.Telefone,
                Endereco = viewModel.Endereco,
                EmailConfirmed = true,
                DataCadastro = DateTime.Now
            };

            var result = await _userManager.CreateAsync(novoCliente, viewModel.Senha!);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(novoCliente, "Cliente");
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(viewModel);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var cliente = await _userManager.FindByIdAsync(id);
            if (cliente == null) return NotFound();

            var viewModel = new ClienteViewModel
            {
                Id = cliente.Id,
                Nome = cliente.Nome,
                Email = cliente.Email!,
                Telefone = cliente.PhoneNumber!,
                Endereco = cliente.Endereco,
                Senha = null
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id,
            [Bind("Id,Nome,Email,Telefone,Endereco")] ClienteViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(viewModel);

            var clienteToUpdate = await _userManager.FindByIdAsync(id);
            if (clienteToUpdate == null) return NotFound();

            try
            {
                clienteToUpdate.Nome = viewModel.Nome;
                clienteToUpdate.Email = viewModel.Email;
                clienteToUpdate.UserName = viewModel.Email;
                clienteToUpdate.NormalizedEmail = viewModel.Email.ToUpper();
                clienteToUpdate.NormalizedUserName = viewModel.Email.ToUpper();
                clienteToUpdate.PhoneNumber = viewModel.Telefone;
                clienteToUpdate.Endereco = viewModel.Endereco;

                var result = await _userManager.UpdateAsync(clienteToUpdate);

                if (result.Succeeded)
                    return RedirectToAction(nameof(Index));

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Erro ao atualizar cliente: " + ex.Message);
            }

            return View(viewModel);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var cliente = await _userManager.FindByIdAsync(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var cliente = await _userManager.FindByIdAsync(id);

            if (cliente != null)
            {
                try
                {
                    var result = await _userManager.DeleteAsync(cliente);

                    if (!result.Succeeded)
                    {
                        TempData["ErrorMessage"] = "Falha ao excluir o cliente.";
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorMessage"] =
                        "Não é possível excluir este cliente, pois ele possui transações vinculadas.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(string id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}

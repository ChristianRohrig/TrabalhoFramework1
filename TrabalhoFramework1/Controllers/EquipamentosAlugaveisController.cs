using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrabalhoFramework1.Data;
using TrabalhoFramework1.Models;
using TrabalhoFramework1.Models.ViewModels;

namespace TrabalhoFramework1.Controllers
{
    [Authorize(Roles = "Funcionario")]
    public class EquipamentosAlugaveisController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipamentosAlugaveisController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var equipamentos = await _context.EquipamentosAlugaveis.ToListAsync();

            var viewModels = equipamentos.Select(e => new EquipamentoAlugavelViewModel
            {
                IdEquipamento = e.IdEquipamento,
                NomeEquipamento = e.NomeEquipamento,
                Tipo = e.Tipo,
                Especificacoes = e.Especificacoes,
                Status = e.Status,
                ValorMensal = e.ValorMensal
            }).ToList();

            return View(viewModels);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var equipamento = await _context.EquipamentosAlugaveis.FirstOrDefaultAsync(m => m.IdEquipamento == id);

            if (equipamento == null) return NotFound();

            var viewModel = new EquipamentoAlugavelViewModel
            {
                IdEquipamento = equipamento.IdEquipamento,
                NomeEquipamento = equipamento.NomeEquipamento,
                Tipo = equipamento.Tipo,
                Especificacoes = equipamento.Especificacoes,
                Status = equipamento.Status,
                ValorMensal = equipamento.ValorMensal
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Funcionario")]
        public IActionResult Create()
        {
            return View(new EquipamentoAlugavelViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Funcionario")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EquipamentoAlugavelViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var equipamento = new EquipamentoAlugavel
                {
                    NomeEquipamento = viewModel.NomeEquipamento,
                    Tipo = viewModel.Tipo,
                    Especificacoes = viewModel.Especificacoes,
                    Status = "Disponível",
                    ValorMensal = viewModel.ValorMensal
                };

                try
                {
                    _context.Add(equipamento);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Não foi possível salvar o equipamento. Verifique se o nome já existe ou se os dados são válidos.");
                }
            }

            return View(viewModel);
        }

        [Authorize(Roles = "Funcionario")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var equipamento = await _context.EquipamentosAlugaveis.FindAsync(id);
            if (equipamento == null) return NotFound();

            var viewModel = new EquipamentoAlugavelViewModel
            {
                IdEquipamento = equipamento.IdEquipamento,
                NomeEquipamento = equipamento.NomeEquipamento,
                Tipo = equipamento.Tipo,
                Especificacoes = equipamento.Especificacoes,
                Status = equipamento.Status,
                ValorMensal = equipamento.ValorMensal
            };

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Funcionario")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EquipamentoAlugavelViewModel viewModel)
        {
            if (id != viewModel.IdEquipamento)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var equipamento = await _context.EquipamentosAlugaveis.FindAsync(id);
                    if (equipamento == null) return NotFound();

                    equipamento.NomeEquipamento = viewModel.NomeEquipamento;
                    equipamento.Tipo = viewModel.Tipo;
                    equipamento.Especificacoes = viewModel.Especificacoes;
                    equipamento.Status = viewModel.Status;
                    equipamento.ValorMensal = viewModel.ValorMensal;

                    _context.Update(equipamento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Erro ao tentar atualizar o equipamento. Verifique a integridade dos dados.");
                    return View(viewModel);
                }

                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        [Authorize(Roles = "Funcionario")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var equipamento = await _context.EquipamentosAlugaveis.FirstOrDefaultAsync(m => m.IdEquipamento == id);

            if (equipamento == null) return NotFound();
            return View(equipamento);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Funcionario")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipamento = await _context.EquipamentosAlugaveis.FindAsync(id);
            if (equipamento != null)
            {
                try
                {
                    _context.EquipamentosAlugaveis.Remove(equipamento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorMessage"] = "Não é possível excluir este equipamento, pois ele está vinculado a um aluguel ativo ou histórico.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EquipamentoAlugavelExists(int id)
        {
            return _context.EquipamentosAlugaveis.Any(e => e.IdEquipamento == id);
        }
    }
}
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrabalhoFramework1.Data;
using TrabalhoFramework1.Models;
using TrabalhoFramework1.Models.ViewModels;
using System.Security.Claims;

namespace TrabalhoFramework1.Controllers
{
    [Authorize]
    public class AlugueisController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AlugueisController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Loja()
        {
            var disponiveis = await _context.EquipamentosAlugaveis
                                            .Where(e => e.Status == "Disponível")
                                            .ToListAsync();

            return View(disponiveis);
        }

        [Authorize(Roles = "Funcionario")]
        public async Task<IActionResult> Registrar()
        {
            ViewBag.Clientes = await _context.Clientes.OrderBy(c => c.Nome).ToListAsync();
            ViewBag.Equipamentos = await _context.EquipamentosAlugaveis
                                                    .Where(e => e.Status == "Disponível")
                                                    .OrderBy(e => e.NomeEquipamento).ToListAsync();

            return View(new AluguelViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Cliente")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarAluguelCarrinho(int equipamentoId)
        {
            var equipamento = await _context.EquipamentosAlugaveis.FindAsync(equipamentoId);

            if (equipamento == null || equipamento.Status != "Disponível")
            {
                TempData["ErrorMessage"] = "Equipamento indisponível para aluguel no momento.";
                return RedirectToAction(nameof(Loja));
            }

            TempData["EquipamentoIdParaAlugar"] = equipamentoId;
            TempData["SuccessMessage"] = $"Equipamento '{equipamento.NomeEquipamento}' selecionado. Prossiga para o checkout.";

            return RedirectToAction(nameof(CheckoutCliente));
        }

        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> CheckoutCliente()
        {
            if (TempData["EquipamentoIdParaAlugar"] is not int equipamentoId)
            {
                TempData["ErrorMessage"] = "Nenhum equipamento foi selecionado para aluguel.";
                return RedirectToAction(nameof(Loja));
            }

            var equipamento = await _context.EquipamentosAlugaveis.FindAsync(equipamentoId);
            if (equipamento == null) return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var viewModel = new AluguelViewModel
            {
                EquipamentoId = equipamento.IdEquipamento,
                NomeEquipamento = equipamento.NomeEquipamento,
                ValorMensal = equipamento.ValorMensal,
                DataInicio = DateTime.Today,
                ClienteId = userId
            };

            return View(viewModel);
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(AluguelViewModel viewModel)
        {
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception("Usuário não autenticado.");

            string? funcionarioId = User.IsInRole("Funcionario") ? userId : null;

            if (User.IsInRole("Cliente"))
            {
                viewModel.ClienteId = userId;
            }

            viewModel.DataFimPrevista = viewModel.DataInicio.AddMonths(viewModel.PeriodoMeses);

            if (viewModel.ValorTotal <= 0)
            {
                ModelState.AddModelError("", "O valor total do aluguel deve ser maior que zero.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Clientes = await _context.Clientes.ToListAsync();
                ViewBag.Equipamentos = await _context.EquipamentosAlugaveis.Where(e => e.Status == "Disponível").ToListAsync();

                if (User.IsInRole("Cliente"))
                {
                    TempData["ErrorMessage"] = "Verifique o período de aluguel e a forma de pagamento.";
                    return View(nameof(CheckoutCliente), viewModel);
                }

                return View(viewModel);
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var equipamento = await _context.EquipamentosAlugaveis.FindAsync(viewModel.EquipamentoId);

                    if (equipamento == null || equipamento.Status != "Disponível")
                    {
                        ModelState.AddModelError("", "O equipamento selecionado não está mais disponível.");
                        await transaction.RollbackAsync();

                        TempData["ErrorMessage"] = "O equipamento selecionado não está mais disponível.";
                        if (User.IsInRole("Cliente"))
                        {
                            return RedirectToAction(nameof(Loja));
                        }

                        ViewBag.Clientes = await _context.Clientes.ToListAsync();
                        ViewBag.Equipamentos = await _context.EquipamentosAlugaveis.Where(e => e.Status == "Disponível").ToListAsync();
                        return View(viewModel);
                    }

                    var pagamento = new Pagamento
                    {
                        TipoPagamento = viewModel.FormaPagamento,
                        Valor = viewModel.ValorTotal,
                        DataPagamento = DateTime.Now,
                        Referencia = "Aluguel Novo",
                        Status = "Pago"
                    };
                    _context.Pagamentos.Add(pagamento);
                    await _context.SaveChangesAsync();

                    var aluguel = new Aluguel
                    {
                        ClienteId = viewModel.ClienteId,
                        EquipamentoId = viewModel.EquipamentoId,
                        FuncionarioId = funcionarioId,
                        DataInicio = viewModel.DataInicio,
                        DataFim = viewModel.DataFimPrevista,
                        ValorTotal = viewModel.ValorTotal,
                        Status = "Ativo",
                        TipoAluguel = "Mensal",
                        Pagamento = pagamento
                    };
                    _context.Alugueis.Add(aluguel);
                    await _context.SaveChangesAsync();

                    equipamento.Status = "Alugado";
                    _context.EquipamentosAlugaveis.Update(equipamento);

                    pagamento.Referencia = $"Aluguel ID {aluguel.IdAluguel}";

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["SuccessMessage"] = $"Aluguel ID {aluguel.IdAluguel} registrado com sucesso!";
                    return RedirectToAction("Index", "Home");
                }
                catch (DbUpdateException)
                {
                    await transaction.RollbackAsync();

                    TempData["ErrorMessage"] = "Ocorreu um erro fatal ao registrar o aluguel. Tente novamente.";

                    if (User.IsInRole("Cliente"))
                    {
                        return RedirectToAction(nameof(Loja));
                    }

                    ViewBag.Clientes = await _context.Clientes.ToListAsync();
                    ViewBag.Equipamentos = await _context.EquipamentosAlugaveis.Where(e => e.Status == "Disponível").ToListAsync();
                    return View(viewModel);
                }
            }
        }

        [HttpPost]
        [Authorize(Roles = "Funcionario")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Encerrar(int id)
        {
            var aluguel = await _context.Alugueis
                                        .Include(a => a.Equipamento)
                                        .FirstOrDefaultAsync(a => a.IdAluguel == id);

            if (aluguel == null)
            {
                TempData["ErrorMessage"] = "Aluguel não encontrado.";
                return RedirectToAction("Alugueis", "Relatorios");
            }

            if (aluguel.Status == "Ativo")
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        aluguel.Status = "Encerrado";
                        aluguel.DataFim = DateTime.Now;
                        _context.Alugueis.Update(aluguel);

                        if (aluguel.Equipamento != null)
                        {
                            aluguel.Equipamento.Status = "Disponível";
                            _context.EquipamentosAlugaveis.Update(aluguel.Equipamento);
                        }

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        TempData["SuccessMessage"] = $"Aluguel ID {id} encerrado com sucesso. Equipamento '{aluguel.Equipamento?.NomeEquipamento}' liberado!";
                    }
                    catch (DbUpdateException)
                    {
                        await transaction.RollbackAsync();
                        TempData["ErrorMessage"] = "Erro ao encerrar o aluguel no banco de dados. A transação foi revertida.";
                    }
                }
            }
            else
            {
                TempData["ErrorMessage"] = "O aluguel já está encerrado ou em status inválido.";
            }

            return RedirectToAction("Alugueis", "Relatorios");
        }
    }
}
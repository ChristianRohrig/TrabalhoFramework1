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
using TrabalhoFramework1.Services;
using System.Collections.Generic;

namespace TrabalhoFramework1.Controllers
{
    [Authorize]
    public class VendasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CarrinhoService _carrinhoService;

        public VendasController(ApplicationDbContext context, CarrinhoService carrinhoService)
        {
            _context = context;
            _carrinhoService = carrinhoService;
        }

        public async Task<IActionResult> Loja()
        {
            var produtos = await _context.Produtos.Where(p => p.QuantidadeEstoque > 0).ToListAsync();
            return View(produtos);
        }

        [Authorize(Roles = "Cliente")]
        public IActionResult Carrinho()
        {
            var itensCarrinho = _carrinhoService.GetCarrinho();

            decimal total = itensCarrinho.Sum(i => i.PrecoUnitario * i.Quantidade);
            ViewBag.TotalCarrinho = total;

            return View(itensCarrinho);
        }

        [HttpPost]
        [Authorize(Roles = "Cliente")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarCarrinho(int produtoId, int quantidade = 1)
        {
            var produto = await _context.Produtos.FindAsync(produtoId);

            if (produto == null || produto.QuantidadeEstoque < quantidade)
            {
                TempData["ErrorMessage"] = "Estoque insuficiente ou produto indisponível.";
                return RedirectToAction(nameof(Loja));
            }

            var itemViewModel = new ItemVendaViewModel
            {
                ProdutoId = produto.IdProduto,
                NomeProduto = produto.Nome,
                PrecoUnitario = produto.PrecoVenda,
                Quantidade = quantidade
            };

            _carrinhoService.AddItem(itemViewModel);
            TempData["SuccessMessage"] = $"{produto.Nome} adicionado ao carrinho.";

            return RedirectToAction(nameof(Loja));
        }

        [HttpPost]
        [Authorize(Roles = "Cliente")]
        [ValidateAntiForgeryToken]
        public IActionResult RemoverItem(int produtoId)
        {
            _carrinhoService.RemoveItem(produtoId);
            TempData["SuccessMessage"] = "Item removido do carrinho.";

            return RedirectToAction(nameof(Carrinho));
        }

        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Checkout()
        {
            var itensCarrinho = _carrinhoService.GetCarrinho();
            if (!itensCarrinho.Any())
            {
                TempData["ErrorMessage"] = "Seu carrinho está vazio. Adicione itens antes de prosseguir.";
                return RedirectToAction(nameof(Loja));
            }

            decimal total = itensCarrinho.Sum(i => i.PrecoUnitario * i.Quantidade);
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var cliente = await _context.Clientes.FindAsync(userId);

            var checkoutViewModel = new VendaViewModel
            {
                ClienteId = userId,
                NomeCliente = cliente?.Nome ?? "Cliente",
                ValorTotal = total,
                Itens = itensCarrinho
            };

            return View(checkoutViewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Cliente")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinalizarCompra(VendaViewModel viewModel)
        {
            var itensCarrinho = _carrinhoService.GetCarrinho();
            if (!itensCarrinho.Any())
            {
                TempData["ErrorMessage"] = "Seu carrinho expirou. Tente adicionar os itens novamente.";
                return RedirectToAction(nameof(Loja));
            }

            viewModel.Itens = itensCarrinho;
            viewModel.ClienteId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            viewModel.ValorTotal = itensCarrinho.Sum(i => i.PrecoUnitario * i.Quantidade);

            var resultado = await Registrar(viewModel);

            if (resultado is RedirectToActionResult)
            {
                _carrinhoService.ClearCarrinho();
            }

            return resultado;
        }

        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Historico()
        {
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;

            var vendas = await _context.Vendas
                .Include(v => v.Itens)
                    .ThenInclude(i => i.Produto)
                .Where(v => v.ClienteId == userId)
                .OrderByDescending(v => v.DataVenda)
                .ToListAsync();

            var alugueis = await _context.Alugueis
                .Include(a => a.Equipamento)
                .Where(a => a.ClienteId == userId)
                .OrderByDescending(a => a.DataInicio)
                .ToListAsync();

            var viewModel = new HistoricoClienteViewModel
            {
                Vendas = vendas,
                Alugueis = alugueis
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Funcionario")]
        public async Task<IActionResult> Registrar()
        {
            ViewBag.Clientes = await _context.Clientes.OrderBy(c => c.Nome).ToListAsync();
            ViewBag.Produtos = await _context.Produtos.Where(p => p.QuantidadeEstoque > 0).OrderBy(p => p.Nome).ToListAsync();

            var viewModel = new VendaViewModel
            {
                Itens = new List<ItemVendaViewModel>()
            };

            return View(viewModel);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(VendaViewModel viewModel)
        {
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception("Usuário não autenticado.");
            string? funcionarioId = User.IsInRole("Funcionario") ? userId : null;

            if (User.IsInRole("Cliente"))
            {
                viewModel.ClienteId = userId;
            }

            if (!ModelState.IsValid || !viewModel.Itens.Any() || string.IsNullOrEmpty(viewModel.ClienteId))
            {
                if (User.IsInRole("Cliente"))
                {
                    TempData["ErrorMessage"] = "Erro nos dados da compra. Tente novamente.";
                    return RedirectToAction(nameof(Checkout));
                }

                ModelState.AddModelError("", "Por favor, selecione pelo menos um item e garanta que todos os campos obrigatórios estejam preenchidos.");
                ViewBag.Clientes = await _context.Clientes.ToListAsync();
                ViewBag.Produtos = await _context.Produtos.ToListAsync();
                return View(viewModel);
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var listaItensVenda = new List<ItemVenda>();
                    decimal valorTotal = 0;

                    foreach (var itemViewModel in viewModel.Itens)
                    {
                        var produto = await _context.Produtos.FindAsync(itemViewModel.ProdutoId);

                        if (produto == null || produto.QuantidadeEstoque < itemViewModel.Quantidade)
                        {
                            ModelState.AddModelError("", $"Estoque insuficiente para o produto '{produto?.Nome ?? "ID " + itemViewModel.ProdutoId}'. Disponível: {produto?.QuantidadeEstoque ?? 0}.");
                            await transaction.RollbackAsync();

                            TempData["ErrorMessage"] = ModelState.FirstOrDefault().Value?.Errors.FirstOrDefault()?.ErrorMessage;
                            return User.IsInRole("Cliente") ? RedirectToAction(nameof(Checkout)) : (IActionResult)View(viewModel);
                        }

                        produto.QuantidadeEstoque -= itemViewModel.Quantidade;
                        valorTotal += itemViewModel.Quantidade * produto.PrecoVenda;

                        listaItensVenda.Add(new ItemVenda
                        {
                            ProdutoId = itemViewModel.ProdutoId,
                            Quantidade = itemViewModel.Quantidade,
                            PrecoUnitario = produto.PrecoVenda
                        });

                        _context.Produtos.Update(produto);
                    }

                    if (valorTotal <= 0)
                    {
                        ModelState.AddModelError("", "O valor total da venda deve ser positivo.");
                        await transaction.RollbackAsync();
                        TempData["ErrorMessage"] = "O valor total da venda deve ser positivo.";
                        return User.IsInRole("Cliente") ? RedirectToAction(nameof(Checkout)) : (IActionResult)View(viewModel);
                    }

                    var pagamento = new Pagamento
                    {
                        TipoPagamento = viewModel.FormaPagamento,
                        Valor = valorTotal,
                        DataPagamento = DateTime.Now,
                        Referencia = "Venda Nova",
                        Status = "Pago"
                    };
                    _context.Pagamentos.Add(pagamento);
                    await _context.SaveChangesAsync();

                    var venda = new Venda
                    {
                        ClienteId = viewModel.ClienteId,
                        FuncionarioId = funcionarioId,
                        DataVenda = DateTime.Now,
                        ValorTotal = valorTotal,
                        FormaPagamento = viewModel.FormaPagamento,
                        TipoVenda = User.IsInRole("Funcionario") ? "Presencial" : "Online",
                        Pagamento = pagamento
                    };
                    _context.Vendas.Add(venda);
                    await _context.SaveChangesAsync();

                    foreach (var item in listaItensVenda)
                    {
                        item.VendaId = venda.IdVenda;
                        _context.ItensVenda.Add(item);
                    }
                    pagamento.Referencia = $"Venda ID {venda.IdVenda}";

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["SuccessMessage"] = $"Venda ID {venda.IdVenda} registrada com sucesso! Valor: {valorTotal:C2}";

                    return RedirectToAction("Index", "Home");
                }
                catch (DbUpdateException)
                {
                    await transaction.RollbackAsync();

                    string errorMessage = User.IsInRole("Cliente") ? "Ocorreu um erro ao processar sua compra. Tente novamente." : "Ocorreu um erro fatal ao salvar a transação. Verifique os dados e tente novamente.";
                    TempData["ErrorMessage"] = errorMessage;

                    return RedirectToAction("Index", "Home");
                }
            }
        }
    }
}
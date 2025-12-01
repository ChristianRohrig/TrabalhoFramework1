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
    public class RelatoriosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RelatoriosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Painel de Relatórios";
            return View();
        }

        public async Task<IActionResult> Vendas()
        {
            var vendas = await _context.Vendas
                                       .Include(v => v.Cliente)
                                       .Include(v => v.Funcionario)
                                       .OrderByDescending(v => v.DataVenda)
                                       .ToListAsync();

            ViewData["Title"] = "Relatório de Vendas";
            return View(vendas);
        }

        [Authorize(Roles = "Funcionario")]
        public async Task<IActionResult> DetalhesVenda(int id)
        {
            var venda = await _context.Vendas
                              .Include(v => v.Cliente)
                              .Include(v => v.Itens)
                                  .ThenInclude(i => i.Produto)
                              .FirstOrDefaultAsync(v => v.IdVenda == id);

            if (venda == null)
            {
                return NotFound();
            }

            var viewModel = new VendaDetalhesViewModel
            {
                IdVenda = venda.IdVenda,
                NomeCliente = venda.Cliente!.Nome,
                DataVenda = venda.DataVenda,
                ValorTotal = venda.ValorTotal,
                FormaPagamento = venda.FormaPagamento,
                ItensVendidos = venda.Itens.Select(item => new ItemVendaDetalhe
                {
                    NomeProduto = item.Produto!.Nome,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = item.PrecoUnitario,
                    Subtotal = item.PrecoUnitario * item.Quantidade
                }).ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Alugueis()
        {
            var alugueis = await _context.Alugueis
                                         .Include(a => a.Cliente)
                                         .Include(a => a.Equipamento)
                                         .Include(a => a.Funcionario)
                                         .OrderByDescending(a => a.DataInicio)
                                         .ToListAsync();

            ViewData["Title"] = "Relatório de Aluguéis";
            return View(alugueis);
        }

        public async Task<IActionResult> Estoque()
        {
            var produtos = await _context.Produtos
                                         .OrderBy(p => p.Nome)
                                         .ToListAsync();

            ViewData["Title"] = "Relatório de Estoque";
            return View(produtos);
        }

        public async Task<IActionResult> Pagamentos()
        {
            var pagamentos = await _context.Pagamentos
                                            .OrderByDescending(p => p.DataPagamento)
                                            .ToListAsync();

            ViewData["Title"] = "Relatório de Pagamentos";
            return View(pagamentos);
        }
    }
}
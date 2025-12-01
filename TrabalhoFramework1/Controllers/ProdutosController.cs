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
    public class ProdutosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProdutosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var produtos = await _context.Produtos.ToListAsync();

            var viewModels = produtos.Select(p => new ProdutoViewModel
            {
                IdProduto = p.IdProduto,
                Nome = p.Nome,
                Categoria = p.Categoria,
                Marca = p.Marca,
                QuantidadeEstoque = p.QuantidadeEstoque,
                PrecoVenda = p.PrecoVenda
            }).ToList();

            return View(viewModels);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var produto = await _context.Produtos.FirstOrDefaultAsync(m => m.IdProduto == id);

            if (produto == null) return NotFound();

            var viewModel = new ProdutoViewModel
            {
                IdProduto = produto.IdProduto,
                Nome = produto.Nome,
                Categoria = produto.Categoria,
                Marca = produto.Marca,
                QuantidadeEstoque = produto.QuantidadeEstoque,
                PrecoVenda = produto.PrecoVenda
            };

            return View(viewModel);
        }

        public IActionResult Create()
        {
            return View(new ProdutoViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProdutoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var produto = new Produto
                {
                    Nome = viewModel.Nome,
                    Categoria = viewModel.Categoria,
                    Marca = viewModel.Marca,
                    QuantidadeEstoque = viewModel.QuantidadeEstoque,
                    PrecoVenda = viewModel.PrecoVenda
                };

                try
                {
                    _context.Add(produto);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Não foi possível salvar as alterações. Verifique se o produto já existe ou se os dados são válidos.");
                }
            }

            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return NotFound();

            var viewModel = new ProdutoViewModel
            {
                IdProduto = produto.IdProduto,
                Nome = produto.Nome,
                Categoria = produto.Categoria,
                Marca = produto.Marca,
                QuantidadeEstoque = produto.QuantidadeEstoque,
                PrecoVenda = produto.PrecoVenda
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProdutoViewModel viewModel)
        {
            if (id != viewModel.IdProduto)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var produto = await _context.Produtos.FindAsync(id);
                    if (produto == null) return NotFound();

                    produto.Nome = viewModel.Nome;
                    produto.Categoria = viewModel.Categoria;
                    produto.Marca = viewModel.Marca;
                    produto.QuantidadeEstoque = viewModel.QuantidadeEstoque;
                    produto.PrecoVenda = viewModel.PrecoVenda;

                    _context.Update(produto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProdutoExists(viewModel.IdProduto))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Erro ao tentar atualizar o produto. Verifique a integridade dos dados.");
                    return View(viewModel);
                }

                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var produto = await _context.Produtos.FirstOrDefaultAsync(m => m.IdProduto == id);

            if (produto == null) return NotFound();
            return View(produto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto != null)
            {
                try
                {
                    _context.Produtos.Remove(produto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorMessage"] = "Não é possível excluir este produto pois ele está vinculado a uma ou mais vendas.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProdutoExists(int id)
        {
            return _context.Produtos.Any(e => e.IdProduto == id);
        }
    }
}
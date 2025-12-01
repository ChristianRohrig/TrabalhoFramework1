using System.Collections.Generic;
using TrabalhoFramework1.Models;

namespace TrabalhoFramework1.Models.ViewModels
{
    public class HistoricoClienteViewModel
    {
        public List<Venda> Vendas { get; set; } = new List<Venda>();
        public List<Aluguel> Alugueis { get; set; } = new List<Aluguel>();
    }
}
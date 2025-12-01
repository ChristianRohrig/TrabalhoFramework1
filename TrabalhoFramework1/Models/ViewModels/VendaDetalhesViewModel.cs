using System;
using System.Collections.Generic;

namespace TrabalhoFramework1.Models.ViewModels
{
    public class ItemVendaDetalhe
    {
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class VendaDetalhesViewModel
    {
        public int IdVenda { get; set; }
        public string NomeCliente { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public string FormaPagamento { get; set; }
        public List<ItemVendaDetalhe> ItensVendidos { get; set; }
    }
}
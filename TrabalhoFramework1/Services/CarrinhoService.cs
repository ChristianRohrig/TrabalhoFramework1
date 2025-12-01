using Microsoft.AspNetCore.Http;
using TrabalhoFramework1.Models.ViewModels;
using System.Text.Json;

namespace TrabalhoFramework1.Services
{
    public class CarrinhoService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ISession _session => _httpContextAccessor.HttpContext?.Session!;
        private const string CarrinhoKey = "CarrinhoSession";

        public CarrinhoService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public List<ItemVendaViewModel> GetCarrinho()
        {
            var carrinhoJson = _session.GetString(CarrinhoKey);
            if (carrinhoJson == null)
            {
                return new List<ItemVendaViewModel>();
            }
            return JsonSerializer.Deserialize<List<ItemVendaViewModel>>(carrinhoJson) ?? new List<ItemVendaViewModel>();
        }

        // Adiciona um item ao Carrinho
        public void AddItem(ItemVendaViewModel item)
        {
            var carrinho = GetCarrinho();
            var itemExistente = carrinho.FirstOrDefault(i => i.ProdutoId == item.ProdutoId);

            if (itemExistente != null)
            {
                itemExistente.Quantidade += item.Quantidade;
            }
            else
            {
                carrinho.Add(item);
            }

            SaveCarrinho(carrinho);
        }

        // Remove um item do Carrinho
        public void RemoveItem(int produtoId)
        {
            var carrinho = GetCarrinho();
            carrinho.RemoveAll(i => i.ProdutoId == produtoId);
            SaveCarrinho(carrinho);
        }

        private void SaveCarrinho(List<ItemVendaViewModel> carrinho)
        {
            var carrinhoJson = JsonSerializer.Serialize(carrinho);
            _session.SetString(CarrinhoKey, carrinhoJson);
        }

        // Limpa o carrinho após a compra
        public void ClearCarrinho()
        {
            _session.Remove(CarrinhoKey);
        }
    }
}
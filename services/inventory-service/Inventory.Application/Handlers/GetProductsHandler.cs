using Inventory.Domain.Entities;
using Inventory.Application.Queries;

namespace Inventory.Application.Handlers
{
    public class GetProductsHandler
    {
        private readonly IProductRepository _repo;
        public GetProductsHandler(IProductRepository repo) => _repo = repo;
        public async Task<List<Product>> Handle(GetProductsQuery q) => await _repo.GetAllAsync();
    }
}

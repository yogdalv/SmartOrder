using Inventory.Application.Commands;
using Inventory.Application.Handlers;
using Inventory.Application.Queries;
using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repo;
        private readonly UpdateStockHandler _updateHandler;
        private readonly GetProductsHandler _getHandler;

        public ProductsController(IProductRepository repo, UpdateStockHandler updateHandler, GetProductsHandler getHandler)
        {
            _repo = repo; _updateHandler = updateHandler; _getHandler = getHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _getHandler.Handle(new GetProductsQuery()));

        [HttpPut("{id}/stock")]
        public async Task<IActionResult> UpdateStock(Guid id, [FromBody] UpdateStockCommand cmd)
        {
            if (id != cmd.ProductId) return BadRequest();
            await _updateHandler.Handle(cmd);
            return NoContent();
        }
    }
}

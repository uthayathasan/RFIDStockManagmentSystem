using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RSMS.Application.Common.Models;
using RSMS.Application.Features.Products.Commands.CreateProduct;
using RSMS.Application.Features.Products.Commands.DeleteProduct;
using RSMS.Application.Features.Products.Commands.UpdateProduct;
using RSMS.Application.Features.Products.Queries.GetProductById;
using RSMS.Application.Features.Products.Queries.GetProducts;
using RSMS.Application.Features.Products.Queries.GetProductStockLevels;
using RSMS.Application.Features.Products.Queries.SearchProducts;

namespace RSMS.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[Authorize]
public sealed class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetProductsQuery query,
        CancellationToken ct)
        => Ok(await mediator.Send(query, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => Ok(await mediator.Send(new GetProductByIdQuery(id), ct));

    [HttpGet("search")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] string term,
        CancellationToken ct)
        => Ok(await mediator.Send(new SearchProductsQuery(term), ct));

    [HttpGet("{id:int}/stock-levels")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductStockLevelDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStockLevels(int id, CancellationToken ct)
        => Ok(await mediator.Send(new GetProductStockLevelsQuery(id), ct));

    [HttpPost]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductCommand command,
        CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateProductCommand command,
        CancellationToken ct)
    {
        command.Id = id;
        await mediator.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteProductCommand(id), ct);
        return NoContent();
    }
}

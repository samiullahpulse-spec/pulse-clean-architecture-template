using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.Common.Models;
using MyProject.Application.DTOs.Products;
using MyProject.Application.Features.Products.Commands.CreateProduct;
using MyProject.Application.Features.Products.Commands.DeleteProduct;
using MyProject.Application.Features.Products.Commands.UpdateProduct;
using MyProject.Application.Features.Products.Queries.GetAllProducts;
using MyProject.Application.Features.Products.Queries.GetProductById;
using MyProject.Application.Features.Products.Queries.GetProducts;
using MyProject.WebAPI.Configurations;

namespace MyProject.WebAPI.Controllers;

/// <summary>Sample CRUD resource demonstrating the CQRS flow end to end.</summary>
[ApiVersion("1.0")]
[Authorize]
public sealed class ProductsController(ISender sender) : ApiControllerBase
{
    /// <summary>Paginated, filterable, sortable list of products.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<PagedResult<ProductDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetProducts(
        [FromQuery] GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(query, cancellationToken);
        return Ok(ApiResponse<PagedResult<ProductDto>>.Ok(result));
    }

    /// <summary>All active products, unpaged (for small lookup lists).</summary>
    [HttpGet("all")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProductDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductDto>>>> GetAllProducts(
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllProductsQuery(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ProductDto>>.Ok(result));
    }

    /// <summary>Single product by id.</summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<ProductDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProductById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductByIdQuery(id), cancellationToken);
        return Ok(ApiResponse<ProductDto>.Ok(result));
    }

    /// <summary>Creates a product. Requires an authenticated user.</summary>
    [HttpPost]
    [ProducesResponseType<ApiResponse<ProductDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> CreateProduct(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = result.Id, version = Request.RouteValues["version"] },
            ApiResponse<ProductDto>.Ok(result, "Product created."));
    }

    /// <summary>Updates a product. Requires an authenticated user.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<ApiResponse<ProductDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> UpdateProduct(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(UpdateProductCommand.From(id, request), cancellationToken);
        return Ok(ApiResponse<ProductDto>.Ok(result, "Product updated."));
    }

    /// <summary>Soft-deletes a product. Requires the Administrator role.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.AdministratorOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteProductCommand(id), cancellationToken);
        return NoContent();
    }
}

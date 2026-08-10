using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace ProductsMicroservice.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductsService _productsService;

    public ProductsController(IProductsService productsService)
        => _productsService = productsService;

    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetProducts()
    {
        List<ProductResponse> products =
            await _productsService.GetProductsAsync();

        return Ok(products);
    }

    [HttpGet("{productID:guid}")]
    public async Task<ActionResult<ProductResponse>> GetProduct(Guid productID)
    {
        ProductResponse? product =
            await _productsService.GetProductByConditionAsync(
                x => x.ProductID == productID);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct([FromBody] ProductAddRequest request)
    {
        ProductResponse? product = await _productsService.AddProductAsync(request);

        return CreatedAtAction(nameof(GetProduct), new { productID = product!.ProductID }, product);
    }

    [HttpPut("{productID:guid}")]
    public async Task<ActionResult<ProductResponse>> UpdateProduct(
        Guid productID,
        [FromBody] ProductUpdateRequest request)
    {
        if (productID != request.ProductID)
            return BadRequest("Product ID in URL and request body must match.");

        ProductResponse? product =
            await _productsService.UpdateProductAsync(request);

        return Ok(product);
    }

    [HttpDelete("{productID:guid}")]
    public async Task<IActionResult> DeleteProduct(Guid productID)
    {
        bool deleted =
            await _productsService.DeleteProductAsync(productID);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

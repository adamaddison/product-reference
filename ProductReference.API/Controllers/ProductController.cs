using Microsoft.AspNetCore.Mvc;
using ProductReference.API.Interfaces;
using ProductReference.Shared.Entities;

namespace ProductReference.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    [Route("category/{id}")]
    public async Task<IActionResult> GetProductsByCategoryId(int id)
    {
        try
        {
            var allProducts = await _service.GetProductsByCategoryId(id);

            return Ok(allProducts);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        try
        {
            var product = await _service.GetProductById(id);

            return Ok(product);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpPatch]
    [Route("{id}/update")]
    public async Task<IActionResult> UpdateProductById(int id, Product newProduct)
    {
        try
        {
            var result = await _service.UpdateProductById(id, newProduct);

            return result ? Ok() : StatusCode(500);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpPut]
    [Route("category/{id}/add")]
    public async Task<IActionResult> AddProductByCategoryId(int id, Product newProduct)
    {
        try
        {
            var result = await _service.AddProductByCategoryId(id, newProduct);

            return result ? Ok() : StatusCode(500);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpDelete]
    [Route("{id}/delete")]
    public async Task<IActionResult> DeleteProductById(int id)
    {
        try
        {
            var result = await _service.DeleteProductById(id);

            return result ? Ok() : StatusCode(500);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }
}
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProductReference.API.Interfaces;
using ProductReference.Shared.Entities;

namespace ProductReference.API.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    [Route("all")]
    public async Task<IActionResult> GetAllCategories()
    {
        try
        {
            var allCategories = await _service.GetAllCategories();

            return Ok(allCategories);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        try
        {
            var category = await _service.GetCategoryById(id);

            return Ok(category);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpPatch]
    [Route("update/{id}")]
    public async Task<IActionResult> UpdateCategory(int id, Category newCategory)
    {
        try
        {
            var result = await _service.UpdateCategoryById(id, newCategory);

            return result ? Ok() : StatusCode(500);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpPut]
    [Route("add")]
    public async Task<IActionResult> AddCategory(Category newCategory)
    {
        try
        {
            var result = await _service.AddCategory(newCategory);

            return result ? Ok() : StatusCode(500);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpDelete]
    [Route("delete/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        try
        {
            var result = await _service.DeleteCategoryById(id);

            return result ? Ok() : StatusCode(500);
        }
        catch(Exception)
        {
            return StatusCode(500);
        }
    }
}
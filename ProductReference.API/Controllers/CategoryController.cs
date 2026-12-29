using Microsoft.AspNetCore.Mvc;
using ProductReference.Shared.Entities;

namespace ProductReference.API.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoryController : ControllerBase
{
    [HttpGet]
    public IActionResult GetCategory()
    {
        return Ok(new Category());
    }
}
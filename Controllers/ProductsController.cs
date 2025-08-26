using MagnakomDemoApi.Models;
using MagnakomDemoApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MagnakomDemoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService service) : ControllerBase
{
    private readonly IProductService _service = service;

    [HttpGet("search")]
    public ActionResult<PagedResult<Product>> Search(
    [FromQuery] string? category,
    [FromQuery] double? minPrice,
    [FromQuery] double? maxPrice,
    [FromQuery] string? q,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? sortBy = "name",
    [FromQuery] string? sortDir = "asc")
        {
             var result = _service.Search(category, minPrice, maxPrice, q, page, pageSize, sortBy, sortDir);
            return Ok(result);
        }


    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(_service.GetAll());

    [HttpGet("{id}")] // <- string now
    public ActionResult<Product> GetById(string id)
    {
        var product = _service.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Create([FromBody] Product p)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var created = _service.Create(p);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(string id, [FromBody] Product p)
    {
        if (p.Id is null || p.Id != id)
            return BadRequest("Route id and body id must match.");

        if (!ModelState.IsValid) return BadRequest(ModelState);

        var ok = _service.Update(p);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        var ok = _service.Delete(id);
        return ok ? NoContent() : NotFound();
    }
}

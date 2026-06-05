using Microsoft.AspNetCore.Mvc;
using Magazine.Core.Models;
using Magazine.Core.Services;

namespace Magazine.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Add([FromBody] Product product)
        {
            var created = _service.Add(product);
            return CreatedAtAction(nameof(Search), new { id = created.Id }, created);
        }

        [HttpDelete("{id}")]
        public IActionResult Remove(Guid id)
        {
            var deleted = _service.Remove(id);
            if (deleted == null) return NotFound();
            return Ok(deleted);
        }

        [HttpPut("{id}")]
        public IActionResult Edit(Guid id, [FromBody] Product product)
        {
            var updated = _service.Edit(id, product);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpGet("{id}")]
        public IActionResult Search(Guid id)
        {
            var product = _service.Search(p => p.Id == id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }
    }
}
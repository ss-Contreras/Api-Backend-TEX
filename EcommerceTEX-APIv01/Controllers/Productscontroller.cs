// Controllers/ProductController.cs
using Microsoft.AspNetCore.Mvc;
using EcommerceTEX_APIv01.Repositories;
using EcommerceTEX_APIv01.Models;
using AutoMapper;

namespace EcommerceTEX_APIv01.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public ProductController(IProductRepository productRepo, IMapper mapper)
        {
            _productRepo = productRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductReadDTO>>> GetProducts([FromQuery] ProductQuery query)
        {
            var result = await _productRepo.GetAllAsync(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductReadDTO>> GetProduct(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            return product != null ? Ok(product) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateProduct([FromForm] ProductCreateDTO dto)
        {
            if (await _productRepo.ExistsByNameAsync(dto.Name))
                return Conflict("Product name already exists");

            var productId = await _productRepo.CreateAsync(dto);
            return CreatedAtAction(nameof(GetProduct), new { id = productId }, productId);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProductUpdateDTO dto)
        {
            if (id != dto.Id) return BadRequest();
            var result = await _productRepo.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productRepo.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id}/toggle-featured")]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var result = await _productRepo.ToggleFeaturedAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
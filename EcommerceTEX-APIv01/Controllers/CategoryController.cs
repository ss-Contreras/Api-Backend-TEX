using EcommerceTEX_APIv01.Models;
using EcommerceTEX_APIv01.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceTEX_APIv01.Controllers
{
    [ApiController]
    [Route("api/category")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _repository;

        public CategoryController(ICategoryRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Category
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryReadDTO>>> GetAll()
        {
            var categories = await _repository.GetAllAsync();
            var categoryDTOs = categories.Select(c => new CategoryReadDTO
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            });

            return Ok(categoryDTOs);
        }

        // GET: api/Category/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryReadDTO>> GetById(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var categoryDTO = new CategoryReadDTO
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return Ok(categoryDTO);
        }

        // POST: api/Category
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CategoryCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.CreateAsync(category);
            // Puedes retornar CreatedAtAction si obtienes el Id generado desde la BD.
            return Ok("Categoría creada exitosamente");
        }

        // PUT: api/Category/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] CategoryUpdateDTO dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar si la categoría existe
            var categoryExistente = await _repository.GetByIdAsync(id);
            if (categoryExistente == null)
            {
                return NotFound();
            }

            // Actualizar propiedades
            categoryExistente.Name = dto.Name;
            categoryExistente.Description = dto.Description;
            categoryExistente.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(categoryExistente);
            return Ok("Categoría actualizada exitosamente");
        }

        // DELETE: api/Category/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            await _repository.DeleteAsync(id);
            return Ok("Categoría eliminada exitosamente");
        }
    }
}

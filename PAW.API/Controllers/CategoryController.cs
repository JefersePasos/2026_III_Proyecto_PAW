using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CategoryController(ICategoryRepository repository) : ControllerBase
    {
        [HttpGet(Name = "GetCategories")]
        public async Task<IEnumerable<CategoryDTO>> GetAll()
        {
            var items = await repository.ReadAsync() ?? [];
            return items.Select(CategoryDTO.ConvertFrom);
        }

        [HttpGet("{id:int}", Name = "GetCategoryById")]
        public async Task<ActionResult<CategoryDTO>> GetById(int id)
        {
            var item = await repository.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return CategoryDTO.ConvertFrom(item);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> Create([FromBody] CategoryDTO dto)
        {
            var entity = CategoryDTO.ConvertTo(dto);
            entity.LastModified = DateTime.Now;
            var result = await repository.CreateAsync(entity);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> Update(int id, [FromBody] CategoryDTO dto)
        {
            var existing = await repository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var entity = CategoryDTO.ConvertTo(dto);
            entity.CategoryId = id;
            entity.LastModified = DateTime.Now;
            var result = await repository.UpdateAsync(entity);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var existing = await repository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var result = await repository.DeleteAsync(existing);
            return Ok(result);
        }
    }
}

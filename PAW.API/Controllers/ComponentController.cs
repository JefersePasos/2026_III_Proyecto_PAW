using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ComponentController(IComponentRepository repository) : ControllerBase
    {
        [HttpGet(Name = "GetComponents")]
        public async Task<IEnumerable<ComponentDTO>> GetAll()
        {
            var items = await repository.ReadAsync() ?? [];
            return items.Select(ComponentDTO.ConvertFrom);
        }

        [HttpGet("{id:int}", Name = "GetComponentById")]
        public async Task<ActionResult<ComponentDTO>> GetById(int id)
        {
            var item = await repository.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return ComponentDTO.ConvertFrom(item);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> Create([FromBody] ComponentDTO dto)
        {
            var entity = ComponentDTO.ConvertTo(dto);
            var result = await repository.CreateAsync(entity);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> Update(int id, [FromBody] ComponentDTO dto)
        {
            var existing = await repository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var entity = ComponentDTO.ConvertTo(dto);
            entity.Id = id;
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

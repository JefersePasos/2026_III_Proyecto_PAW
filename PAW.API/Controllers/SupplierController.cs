using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SupplierController(ISupplierRepository repository) : ControllerBase
    {
        [HttpGet(Name = "GetSuppliers")]
        public async Task<IEnumerable<SupplierDTO>> GetAll()
        {
            var items = await repository.ReadAsync() ?? [];
            return items.Select(SupplierDTO.ConvertFrom);
        }

        [HttpGet("{id:int}", Name = "GetSupplierById")]
        public async Task<ActionResult<SupplierDTO>> GetById(int id)
        {
            var item = await repository.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return SupplierDTO.ConvertFrom(item);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> Create([FromBody] SupplierDTO dto)
        {
            var entity = SupplierDTO.ConvertTo(dto);
            entity.LastModified = DateTime.Now;
            var result = await repository.CreateAsync(entity);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> Update(int id, [FromBody] SupplierDTO dto)
        {
            var existing = await repository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var entity = SupplierDTO.ConvertTo(dto);
            entity.SupplierId = id;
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

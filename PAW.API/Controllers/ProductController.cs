using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController(ILogger<ProductController> logger, IProductRepository productRepository) : ControllerBase
    {
        [HttpGet(Name = "GetProducts")]
        public async Task<IEnumerable<ProductDTO>> GetAll()
        {
            var products = await productRepository.ReadAsync() ?? [];
            return products.Select(ProductDTO.ConvertFrom);
        }

        [HttpGet("{id:int}", Name = "GetProductById")]
        public async Task<ActionResult<ProductDTO>> GetById(int id)
        {
            var product = await productRepository.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return ProductDTO.ConvertFrom(product);
        }

        [HttpGet("{id:int}/details", Name = "GetProductDetails")]
        public async Task<ActionResult<ProductDetailDTO>> GetDetails(int id)
        {
            var product = await productRepository.FindWithDetailsAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return ProductDetailDTO.ConvertFrom(product);
        }

        [HttpPost(Name = "CreateProduct")]
        public async Task<ActionResult<bool>> Create([FromBody] ProductDTO dto)
        {
            var entity = ProductDTO.ConvertTo(dto);
            entity.ProductId = 0;
            entity.LastModified = DateTime.Now;
            var result = await productRepository.CreateAsync(entity);
            return Ok(result);
        }

        [HttpPut("{id:int}", Name = "UpdateProduct")]
        public async Task<ActionResult<bool>> Update(int id, [FromBody] ProductDTO dto)
        {
            var existing = await productRepository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var entity = ProductDTO.ConvertTo(dto);
            entity.ProductId = id;
            entity.LastModified = DateTime.Now;
            var result = await productRepository.UpdateAsync(entity);
            return Ok(result);
        }

        [HttpDelete("{id:int}", Name = "DeleteProduct")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var existing = await productRepository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var result = await productRepository.DeleteAsync(existing);
            return Ok(result);
        }

        /*[HttpPost("filter", Name = "FilterProducts")]
        public async Task<IEnumerable<Product>> Filter(ConditionViewModel condition)
        {
            var predicate = ConditionResolver<Product>.ResolveCondition(condition.Criteria, condition.Property, condition.Value, condition.Start, condition.End);
            var results = await businessProduct.Filter(predicate);
            return results;
        }*/

        // Guardado en lote (version original del proyecto): crea o actualiza segun ProductId
        [HttpPost("bulk", Name = "SaveProducts")]
        public async Task<bool> Save([FromBody] IEnumerable<Product> Products)
        {
            foreach (var p in Products)
            {
                if (p.ProductId > 0)
                    await productRepository.UpdateAsync(p);
                else await productRepository.CreateAsync(p);
            }
            return true;
        }
    }
}

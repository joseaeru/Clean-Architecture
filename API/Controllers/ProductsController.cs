using Application.DTO;
using Application.Features.Products.Commands;
using Application.Features.Products.Queries;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;

        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetById(string id)
        {
            GetProductByIdQuery query = new GetProductByIdQuery(_repository);
            ProductDTO? products = await query.Execute(new ProductDTO { Id = Guid.Parse(id) });
            return Ok(products);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            GetAllProductsQuery query = new GetAllProductsQuery(_repository);
            List<ProductDTO>? products = await query.Execute();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDTO dto)
        {
            CreateProductCommand command = new(_repository); //INYECCION MEDIANTE DEPENDENCY INJECTION
            ProductDTO? created = await command.ExecuteAsync(dto);
            return CreatedAtAction("CREATE", new { id = created.Id }, created);
        }

    }
}

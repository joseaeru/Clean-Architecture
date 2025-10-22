using Application.DTO;
using Application.Interfaces;

namespace Application.Features.Products.Queries
{
    public class GetAllProductsQuery
    {
        private readonly IProductRepository _repository;

        public GetAllProductsQuery(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductDTO>> Execute()
        {
            var products = await _repository.GetAllAsync();
            return products.Select(p => new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            }).ToList();
        }
    }
}

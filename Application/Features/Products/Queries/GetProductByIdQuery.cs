
using Application.DTO;
using Application.Interfaces;

namespace Application.Features.Products.Queries
{
    public class GetProductByIdQuery
    {

        private readonly IProductRepository _repository;


        public GetProductByIdQuery(IProductRepository repository)
        {
            _repository = repository;
        }


        public async Task<ProductDTO?> Execute(ProductDTO dto)
        {
            var products = await _repository.GetByIdAsync(dto.Id);
            return products;
        }


    }
}

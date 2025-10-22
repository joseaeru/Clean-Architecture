using Application.DTO;

namespace Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductDTO>> GetAllAsync();
        Task<ProductDTO?> GetByIdAsync(Guid id);
        Task<ProductDTO?> AddAsync(CreateProductDTO product);
    }
}

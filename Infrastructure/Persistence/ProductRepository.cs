using Application.DTO;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Persistence
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;

        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ProductDTO>> GetAllAsync()
        {
            List<ProductDTO> productDTOs = new List<ProductDTO>();

            foreach (var product in await _db.Product.ToListAsync())
            {
                productDTOs.Add(new ProductDTO { Id = product.Id, Name = product.Name, Price = product.Price });
            }

            return productDTOs;
        }


        public async Task<ProductDTO?> GetByIdAsync(Guid id)
        {
            ProductEntity? product = await _db.Product.FindAsync(id) ?? new ProductEntity();
            return new ProductDTO { Id = product.Id, Name = product.Name, Price = product.Price };
        }

        public async Task<ProductDTO?> AddAsync(CreateProductDTO product)
        {
            ProductEntity newProduct = new ProductEntity { Name = product.Name, Price = product.Price };
            _db.Product.Add(newProduct);
            var result = await _db.SaveChangesAsync();

            if (result > 0)
            {
                return new ProductDTO { Id = newProduct.Id, Name = newProduct.Name, Price = newProduct.Price };
            }

            return null;
        }
    }
}

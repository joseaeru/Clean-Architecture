using Application.DTO;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Features.Products.Commands
{
    /// <summary>
    /// Caso de uso para crear un producto.
    /// </summary>
    public class CreateProductCommand
    {
        private readonly IProductRepository _repository;

        public CreateProductCommand(IProductRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        /// <summary>
        /// Crea un producto a partir del DTO y devuelve el ProductDto resultante.
        /// </summary>
        public async Task<ProductDTO> ExecuteAsync(CreateProductDTO dto)
        {
            if (dto is null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("El nombre es obligatorio.", nameof(dto.Name));
            }

            if (dto.Price <= 0)
            {
                throw new ArgumentException("El precio debe ser mayor o igual a 0.", nameof(dto.Price));
            }

            ProductDTO? newProduct = await _repository.AddAsync(dto);

            if (newProduct is null)
            {
                throw new ArgumentNullException(nameof(newProduct));
            }

            return new ProductDTO
            {
                Id = newProduct.Id,
                Name = newProduct.Name,
                Price = newProduct.Price
            };
        }
    }
}

using Catalog.Commands;
using Catalog.Entities;
using Catalog.Mappers;
using Catalog.Repositories;
using MediatR;

namespace Catalog.Handlers
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IProductRepository _productRepository;
        public UpdateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            
            var existingProduct = await _productRepository.GetProduct(request.Id);
            if (existingProduct == null)
            {
                throw new KeyNotFoundException($"Product with ID {request.Id} not found.");
            }
            var brand = await _productRepository.GetBrandByIdAsync(request.BrandId);
            var type = await _productRepository.GetTypeByIdAsync(request.TypeId);
            if (brand == null || type ==null )
            {
                throw new ApplicationException("Invalid Brand or Type specified");
            }
            Product updatedProduct = request.ToUpdateEntity( existingProduct, brand ,type );
            
            return await _productRepository.UpdateProduct(updatedProduct);



        }
    }
}

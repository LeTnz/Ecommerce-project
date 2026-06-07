using Catalog.Commands;
using Catalog.Mappers;
using Catalog.Repositories;
using Catalog.Responses;
using MediatR;

namespace Catalog.Handlers
{
    public class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, ProductResponse>
    {
        private readonly IProductRepository _repository;
        public CreateProductCommandHandler(IProductRepository productRepository) 
        {
            _repository = productRepository;
        }
        public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var brand = await _repository.GetBrandByIdAsync(request.BrandId);
            var type = await _repository.GetTypeByIdAsync(request.TypeId);

            if (brand == null || type == null)
            {
                throw new ApplicationException("Invalid Brand or Type specified");
            }
            var productEntity = request.ToEntity(brand, type);
            var newProduct = await _repository.CreateProduct(productEntity);
            return newProduct.ToResponse();
        }
    }
}

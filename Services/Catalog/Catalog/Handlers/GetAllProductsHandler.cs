using Catalog.Queries;
using Catalog.Repositories;
using Catalog.Responses;
using Catalog.Mappers;
using MediatR;
using Catalog.Specifications;

namespace Catalog.Handlers
{
    public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, Pagination<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;
        public GetAllProductsHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Pagination<ProductResponse>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var productsList = await _productRepository.GetProducts(request.CatalogSpecParams);
            var productResponseList = productsList.ToResponse();
            return productResponseList;

        }

    }
}

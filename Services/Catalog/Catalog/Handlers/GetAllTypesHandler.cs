using Catalog.Queries;
using Catalog.Repositories;
using Catalog.Responses;
using Catalog.Mappers;
using MediatR;

namespace Catalog.Handlers
{
    public class GetAllTypesHandler : IRequestHandler<GetAllTypesQuery, IList<TypesResponse>>
    {
        private readonly ITypeRepository _typeRepository;
        public GetAllTypesHandler(ITypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }

        public async Task<IList<TypesResponse>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
        {
            var typesList = await _typeRepository.GetAllTypes();

            //return TypeExtension.ToResponseList(typeList);
            return typesList.ToResponseList();

        }
    }
}

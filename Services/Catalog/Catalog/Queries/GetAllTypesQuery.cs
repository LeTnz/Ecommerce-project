using MediatR;
using Catalog.Responses;

namespace Catalog.Queries
{
    public class GetAllTypesQuery : IRequest<IList<TypesResponse>>
    {
    }
}

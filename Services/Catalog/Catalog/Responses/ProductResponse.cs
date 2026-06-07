using Catalog.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Catalog.Responses
{
    public record  ProductResponse
    {
        public string Id { get; init; }
        public string Name { get; init; }
        public string Summary { get; init; }
        public string Description { get; init; }
        public string ImageFile { get; init; }
        public BrandResponse Brand { get; init; }
        public TypesResponse Type { get; init; }
        public decimal Price { get; init; }
        public DateTimeOffset CreatedDate { get; init; }


        ///////////////////SOLUTION DU PROF/////////////////////
        //public string Id { get; init; }
        //public string Name { get; init; }
        //public string Summary { get; init; }
        //public string Description { get; init; }
        //public string ImageFile { get; init; }
        //public ProductBrand Brand { get; init; }
        //public ProductType Type { get; init; }
        //[BsonRepresentation(BsonType.Decimal128)]
        //public decimal Price { get; init; }
        //public DateTimeOffset CreatedData { get; init; }

    }
}

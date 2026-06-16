using Catalog.Commands;
using Catalog.DTOs;
using Catalog.Entities;
using Catalog.Responses;
using Catalog.Specifications;

namespace Catalog.Mappers
{
    public static class ProductMapper
    {
        public static ProductResponse ToResponse(this Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Summary = product.Summary,
                Description = product.Description,
                ImageFile = product.ImageFile,
                Price = product.Price,
                Brand = new BrandResponse
                {
                    Id = product.Brand.Id,
                    Name = product.Brand.Name
                },
                Type = new TypesResponse
                {
                    Id = product.Type.Id,
                    Name = product.Type.Name
                },
                CreatedDate = product.CreatedDate
            };

        }
        public static IEnumerable<ProductResponse> ToResponseList(this IEnumerable<Product> products) =>
            products.Select(p => p.ToResponse());

        public static Pagination<ProductResponse> ToResponse(this Pagination<Product> pagination) =>
            new Pagination<ProductResponse>(
                    pagination.PageIndex,
                    pagination.PageSize,
                    pagination.Count,
                    pagination.Data.Select(p => p.ToResponse()).ToList()
                );
        public static Product ToEntity(this CreateProductCommand command, ProductBrand brand, ProductType type)
        {
            return new Product
            {
                Name = command.Name,
                Summary = command.Summary,
                Description = command.Description,
                ImageFile = command.ImageFile,
                Price = command.Price,
                Brand = brand,
                Type = type,
                CreatedDate = DateTimeOffset.UtcNow

            };
        }
        public static Product ToUpdateEntity(this UpdateProductCommand command, Product existing, ProductBrand brand, ProductType type)
        {
            return new Product
            {
                Id = existing.Id,
                Name = command.Name,
                Summary = command.Summary,
                ImageFile = command.ImageFile,
                Brand = brand,
                Type = type,
                Price = command.Price,
                CreatedDate = existing.CreatedDate //Preserving the existing date
            };
        }
        public static ProductDto ToDto(this ProductResponse product)
        {
            if (product == null) return null;
            return new ProductDto(
                product.Id,
                product.Name,
                product.Summary,
                product.Description,
                product.ImageFile,
                new BrandDto(product.Brand.Id, product.Brand.Name),
                new TypeDto(product.Type.Id, product.Type.Name),
                product.Price,
                DateTimeOffset.UtcNow
            );

        }
        public static UpdateProductCommand ToCommand(this UpdateProductDto command, string id)
        {
            return new UpdateProductCommand
            {
                Id = id,
                Name = command.Name,
                Summary = command.Summary,
                Description = command.Description,
                ImageFile = command.ImageFile,
                BrandId = command.BrandId,
                TypeId = command.TypeId,
                Price = command.Price
            };

        }
    }
}

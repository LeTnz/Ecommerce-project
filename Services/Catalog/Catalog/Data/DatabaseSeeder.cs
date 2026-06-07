using Catalog.Entities; 
using MongoDB.Driver;
using System.Text.Json;
using System;


namespace Catalog.Data
{
    public class DatabaseSeeder
    {
        public static async Task SeedAsync(IConfiguration configuration)
        {
            //var client = new MongoClient(configuration["DatabaseSettings:ConnectionString"]);
            //var db = client.GetDatabase(configuration["DatabaseSettings:DatabaseName"]);
            //var products = db.GetCollection<Product>(configuration["DatabaseSettings:ProductCollectionName"]);
            //var brands = db.GetCollection<ProductBrand>(configuration["DatabaseSettings:BrandCollectionName"]);
            //var types = db.GetCollection<ProductType>(configuration["DatabaseSettings:TypeCollectionName"]);
            //var SeedBasePath = Path.Combine("Data", "SeedData");
            
            //// Seed Brands
            //List<ProductBrand> brandList = new();
            //if ((await brands.CountDocumentsAsync(_ => true)) == 0)
            //{
            //    var brandData = await File.ReadAllTextAsync(Path.Combine(SeedBasePath, "brands.json"));
            //    brandList = JsonSerializer.Deserialize<List<ProductBrand>>(brandData);
            //    await brands.InsertManyAsync(brandList);
            //}
            //else
            //{
            //    brandList = await brands.Find(_ => true).ToListAsync();

            //}

            //// Seed Types
            //List<ProductType> typeList = new();
            //if ((await types.CountDocumentsAsync(_ => true)) == 0)
            //{
            //    var typeData = await File.ReadAllTextAsync(Path.Combine(SeedBasePath, "types.json"));
            //    typeList = JsonSerializer.Deserialize<List<ProductType>>(typeData);
            //    await types.InsertManyAsync(typeList);
            //}
            //else
            //{
            //    typeList = await types.Find(_ => true).ToListAsync();

            //}

            //// Seed Products
            //List<Product> productList = new();
            //if ((await products.CountDocumentsAsync(_ => true)) == 0)
            //{
            //    var productData = await File.ReadAllTextAsync(Path.Combine(SeedBasePath, "products.json"));
            //    productList = JsonSerializer.Deserialize<List<Product>>(productData);
            //    foreach (var product in productList)
            //    {
            //        //Reset Id to let Mongo generate one
            //        product.Id = null;
            //        //Default CreatedData to now if not set
            //        if (product.CreatedDate == default)
            //        {
            //            product.CreatedDate = DateTimeOffset.UtcNow;
            //        }

            //    }
            //    await products.InsertManyAsync(productList);
            //}
            //else
            //{
            //    productList = await products.Find(_ => true).ToListAsync();
            //}
        }
    }
}

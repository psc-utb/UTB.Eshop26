using Microsoft.EntityFrameworkCore;
using UTB.Eshop.Domain.Entities;
using UTB.Eshop.Infrastructure.Database;
using UTB.Eshop.Infrastructure.Repository;

namespace UTB.Eshop.Infrastructure.Tests.Repository
{
    public class RepositoryTests
    {
        public class AddTests
        {

            [Fact]
            public void AddProduct_Positive_TestProductWithImageSrc()
            {
                // Arrange

                //Install Nuget package: Microsoft.EntityFrameworkCore.InMemory
                //database is created in memory
                DbContextOptions options = new DbContextOptionsBuilder<EshopDbContext>()
                                           .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                                           .Options;
                var databaseContext = new EshopDbContext(options);
                databaseContext.Database.EnsureCreated();
                //remove possible existing data
                databaseContext.Products.RemoveRange(databaseContext.Products);
                databaseContext.SaveChanges();



                ProductRepository repository = new ProductRepository(databaseContext);


                Product testProduct = GetTestProduct();



                //Act
                repository.Add(testProduct);



                // Assert
                Assert.Single(databaseContext.Products);

                Product addedProduct = databaseContext.Products.Last();
                Assert.Same(testProduct, addedProduct);
                //or
                Assert.Equal(testProduct.Id, addedProduct.Id);
                Assert.Matches(testProduct.Name, addedProduct.Name);
                Assert.Equal(testProduct.Price, addedProduct.Price);
                Assert.Matches(testProduct.ImageSrc, addedProduct.ImageSrc);

            }



            Product GetTestProduct()
            {
                return new Product()
                {
                    Id = 1,
                    Name = "produkt",
                    Price = 10,
                    ImageSrc = "img/product/UploadImageFile.png",
                };
            }

        }
    }
}

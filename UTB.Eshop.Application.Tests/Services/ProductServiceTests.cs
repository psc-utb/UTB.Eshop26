using Moq;
using UTB.Eshop.Application.Implementation;
using UTB.Eshop.Application.ViewModels;
using UTB.Eshop.Domain.Entities;
using UTB.Eshop.Domain.Entities.Interfaces;
using UTB.Eshop.Domain.Entities.Interfaces.Repository;
using UTB.Eshop.Domain.Entities.Interfaces.Storage;

namespace UTB.Eshop.Application.Tests.Services
{
    public class ProductServiceTests
    {
        public class CreateTests
        {

            [Fact]
            public async Task CreateProduct_Positive_TestProductWithFile()
            {
                // Arrange

                List<Product> products = new List<Product>();

                //mock IFile
                Mock<IFile> iffMock = new Mock<IFile>();
                iffMock.Setup(iff => iff.CopyToAsync(It.IsAny<Stream>(), CancellationToken.None))
                                        .Callback<Stream, CancellationToken>((stream, token) =>
                                        {
                                            return;
                                        })
                                        .Returns(Task.CompletedTask);

                //mock IProductRepository
                Mock<IProductRepository> productRepositoryMock = new Mock<IProductRepository>();
                productRepositoryMock.Setup(fu => fu.Add(It.IsAny<Product>())).Callback<Product>((product) => Task.Run(() => products.Add(product)));

                //mock IFileStorage
                var pathToImage = "img/product/UploadImageFile.png";
                var fileStorageMock = new Mock<IFileStorage>();
                fileStorageMock.Setup(fu => fu.FileUpload(It.IsAny<IFile>(), It.IsAny<string>())).Returns(() => pathToImage);

                //create instance of ProductAppService
                ProductAppService service = new ProductAppService(productRepositoryMock.Object, fileStorageMock.Object);

                //create test product
                ProductViewModel testProduct = GetTestProduct(iffMock.Object);



                //Act
                service.Create(testProduct);



                // Assert
                Assert.Single(products);

                Product addedProduct = products.First();
                Assert.Same(testProduct, addedProduct);
                Assert.NotNull(addedProduct.ImageSrc);
                Assert.Matches(pathToImage, addedProduct.ImageSrc);

            }

            ProductViewModel GetTestProduct(IFile iFile)
            {
                return new ProductViewModel()
                {
                    Id = 1,
                    Name = "produkt",
                    Price = 10,
                    ImageSrc = null,
                    Image = iFile
                };
            }

        }
    }
}

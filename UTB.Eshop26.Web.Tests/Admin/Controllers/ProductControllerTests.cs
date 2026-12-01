using Microsoft.AspNetCore.Mvc;
using Moq;
using UTB.Eshop.Application.Abstraction;
using UTB.Eshop.Application.ViewModels;
using UTB.Eshop.Domain.Entities;
using UTB.Eshop26.Areas.Admin.Controllers;

namespace UTB.Eshop26.Web.Tests.Admin.Controllers
{
    public class ProductControllerTests
    {

        public class CreateTests
        {
            Mock<IProductAppService> ArrangeProductService_Create(List<Product> products)
            {
                Mock<IProductAppService> mockProductAppService = new Mock<IProductAppService>();
                mockProductAppService.Setup(productAppService =>
                                            productAppService.Create(It.IsAny<ProductViewModel>()))
                                            .Callback<ProductViewModel>(product => { products.Add(product); return; });

                return mockProductAppService;
            }

            Mock<IProductAppService> ArrangeProductService_Create()
            {
                Mock<IProductAppService> mockProductAppService = new Mock<IProductAppService>();
                mockProductAppService.Setup(productAppService =>
                                            productAppService.Create(It.IsAny<ProductViewModel>()))
                                            .Callback<ProductViewModel>(product => { return; });

                return mockProductAppService;
            }

            ProductViewModel ArrangeProductViewModel_TestProductWithoutImage()
            {
                return new ProductViewModel
                {
                    Name = "Test Product",
                    Description = "Test Description",
                    Price = 10.0,
                    ImageSrc = null,
                    Image = null
                };
            }

            ProductViewModel ArrangeProductViewModel_TestProductWithoutAllData()
            {
                return new ProductViewModel
                {
                    Name = null,
                    Description = null,
                    Price = 0,
                    ImageSrc = null,
                    Image = null
                };
            }


            [Fact]
            public void CreateProduct_Positive_TestProductWithoutImage()
            {
                // Arrange
                List<Product> products = new List<Product>();
                Mock<IProductAppService> mockProductAppService = ArrangeProductService_Create(products);

                ProductController productController = new ProductController(mockProductAppService.Object);
                ProductViewModel product = ArrangeProductViewModel_TestProductWithoutImage();

                // Act
                IActionResult result = productController.Create(product);

                // Assert
                Assert.Contains(product, products);
                Assert.Single(products);
                Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal(nameof(ProductController.Select), ((RedirectToActionResult)result).ActionName);
            }


            [Fact]
            public void CreateProduct_Negative_ProductWithoutAllData()
            {
                // Arrange
                List<Product> products = new List<Product>();
                Mock<IProductAppService> mockProductAppService = ArrangeProductService_Create(products);

                ProductController productController = new ProductController(mockProductAppService.Object);
                ProductViewModel product = ArrangeProductViewModel_TestProductWithoutAllData();

                productController.ModelState.AddModelError(nameof(Product.Name), "The Name field is required.");

                // Act
                IActionResult result = productController.Create(product);

                // Assert
                Assert.Empty(products);
                Assert.IsType<ViewResult>(result);
                ViewResult viewResult = (ViewResult)result;
                Assert.Null(viewResult.ViewName);
                ProductViewModel? productModel = viewResult.Model as ProductViewModel;
                Assert.NotNull(productModel);
            }
        }

    }
}

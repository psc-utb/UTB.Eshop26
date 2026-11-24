using UTB.Eshop.Application.Abstraction;
using UTB.Eshop.Application.ViewModels;
using UTB.Eshop.Domain.Entities;
using UTB.Eshop.Domain.Entities.Interfaces.Repository;
using UTB.Eshop.Domain.Entities.Interfaces.Storage;

namespace UTB.Eshop.Application.Implementation
{
    public class ProductAppService : IProductAppService
    {
        IProductRepository _productRepository;
        IFileStorage _fileStorage;

        readonly string imageFolder = Path.Combine("img", "products");

        public ProductAppService(IProductRepository productRepository, IFileStorage fileStorage)
        {
            _productRepository = productRepository;
            _fileStorage = fileStorage;
        }

        public IList<Product> SelectAll()
        {
            return _productRepository.GetAll().ToList();
        }

        public void Create(ProductViewModel product)
        {
            if (product.Image != null)
            {
                string imageSrc = _fileStorage.FileUpload(product.Image, imageFolder);
                product.ImageSrc = imageSrc;
            }

            _productRepository.Add(product);
        }

        public bool Delete(int id)
        {
            bool deleted = false;

            Product? product = _productRepository.GetById(id);

            if (product != null)
            {
                if (String.IsNullOrEmpty(product.ImageSrc) == false)
                {
                    _fileStorage.Delete(product.ImageSrc);
                }
                _productRepository.Delete(product);
                deleted = true;
            }

            return deleted;
        }
    }
}

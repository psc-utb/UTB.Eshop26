using UTB.Eshop.Domain.Entities;
using UTB.Eshop.Application.ViewModels;

namespace UTB.Eshop.Application.Abstraction
{
    public interface IProductAppService
    {
        IList<Product> SelectAll();
        void Create(ProductViewModel product);
        bool Delete(int id);
    }
}


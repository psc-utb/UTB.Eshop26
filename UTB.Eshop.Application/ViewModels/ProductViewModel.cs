using UTB.Eshop.Domain.Entities;
using UTB.Eshop.Domain.Entities.Interfaces;
using UTB.Eshop.Domain.Validations;

namespace UTB.Eshop.Application.ViewModels
{
    public class ProductViewModel : Product
    {
        public IFile? Image { get; set; }
    }
}

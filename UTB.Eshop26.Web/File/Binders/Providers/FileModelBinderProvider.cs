using Microsoft.AspNetCore.Mvc.ModelBinding;
using UTB.Eshop.Domain.Entities.Interfaces;

namespace UTB.Eshop26.Web.File.Binders.Providers
{
    public sealed class FileModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            if (context.Metadata.ModelType == typeof(IFile))
            {
                return new FileModelBinder();
            }

            return null;
        }
    }
}

using Microsoft.AspNetCore.Mvc.ModelBinding;
using UTB.Eshop.Domain.Entities.Interfaces;
using UTB.Eshop26.Web.File.Adapters;

namespace UTB.Eshop26.Web.File.Binders
{
    public sealed class FileModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            ArgumentNullException.ThrowIfNull(bindingContext);

            IFormFile? formFile =
                bindingContext.HttpContext.Request.Form.Files
                    .GetFile(bindingContext.ModelName);

            if (formFile is null)
            {
                return Task.CompletedTask;
            }

            IFile file = new FormFileAdapter(formFile);

            bindingContext.Result = ModelBindingResult.Success(file);

            return Task.CompletedTask;
        }
    }
}

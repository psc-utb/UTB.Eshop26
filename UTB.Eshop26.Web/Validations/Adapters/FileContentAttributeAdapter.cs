using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;
using UTB.Eshop.Domain.Validations;

namespace UTB.Eshop26.Web.Validations.Adapters
{
    public class FileContentAttributeAdapter : AttributeAdapterBase<FileContentAttribute>
    {
        public FileContentAttributeAdapter(FileContentAttribute attribute, IStringLocalizer? stringLocalizer)
            : base(attribute, stringLocalizer)
        {
        }

        public override void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-filecontent", $"The {context.ModelMetadata.Name} file is not {Attribute.ContentType} type.");
            MergeAttribute(context.Attributes, "data-val-filecontent-type", Attribute.ContentType);
        }

        public override string GetErrorMessage(ModelValidationContextBase validationContext)
        {
            return base.GetErrorMessage(validationContext.ModelMetadata, validationContext.ModelMetadata.GetDisplayName());
        }
    }
}

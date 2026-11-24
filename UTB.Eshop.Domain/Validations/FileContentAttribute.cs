using System.ComponentModel.DataAnnotations;
using UTB.Eshop.Domain.Entities.Interfaces;

namespace UTB.Eshop.Domain.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class FileContentAttribute : ValidationAttribute
    {
        public string ContentType { get; }
        public FileContentAttribute(string contentType)
        {
            this.ContentType = contentType;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }
            else if (value is IFile file)
            {
                if (file.ContentType.ToLower().Contains(ContentType.ToLower()))
                {
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult($"The {validationContext.MemberName} file is not {ContentType} type.");
                }
            }
            else
            {
                throw new ArgumentException($"The {nameof(FileContentAttribute)} is not implemented for the type: {value.GetType()}");
            }
        }
    }
}

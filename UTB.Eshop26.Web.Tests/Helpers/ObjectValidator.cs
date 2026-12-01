using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace UTB.Eshop26.Web.Tests.Helpers
{
    internal class ObjectValidator : IObjectModelValidator
    {
        bool _bypassValidation;
        public ObjectValidator(bool bypassValidation)
        {
            _bypassValidation = bypassValidation;
        }

        public void Validate(ActionContext actionContext, ValidationStateDictionary? validationState, string prefix, object? model)
        {
            if (_bypassValidation == false && model != null)
            {
                var context = new ValidationContext(model, serviceProvider: null, items: null);
                var results = new List<ValidationResult>();

                bool isValid = Validator.TryValidateObject(
                    model, context, results,
                    validateAllProperties: true
                );

                if (!isValid)
                    results.ForEach((r) =>
                    {
                        foreach (var memberName in r.MemberNames)
                            actionContext.ModelState.AddModelError(memberName, r.ErrorMessage);
                    });
            }
        }
    }
}

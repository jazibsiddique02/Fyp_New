using System.ComponentModel.DataAnnotations;

namespace FYP.Models.DataAnnotations
{
    public class LessThanAttribute: ValidationAttribute
    {
        private readonly string _otherProperty;

        public LessThanAttribute(string otherProperty)
        {
            _otherProperty = otherProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var currentValue = (double?)value ?? 1;
            var otherPropertyInfo = validationContext.ObjectType.GetProperty(_otherProperty);

            if (otherPropertyInfo == null)
            {
                return new ValidationResult($"Unknown property: {_otherProperty}");
            }

            var otherValue = (double?)otherPropertyInfo.GetValue(validationContext.ObjectInstance) ?? 100;

            if (currentValue >= otherValue)
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}


using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Application.UseCases
{
    public class ValidNameAttribute : ValidationAttribute
    {
        private readonly int _minLength;
        private readonly int _maxLength;

        public ValidNameAttribute(int minLength = 3, int maxLength = 50)
        {
            _minLength = minLength;
            _maxLength = maxLength;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var displayName = validationContext.DisplayName;

            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return new ValidationResult($"{displayName} is required.");

            var name = value.ToString()!;

            if (name.Length < _minLength)
                return new ValidationResult($"{displayName} must be at least {_minLength} characters.");

            if (name.Length > _maxLength)
                return new ValidationResult($"{displayName} cannot exceed {_maxLength} characters.");

            if (!Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
                return new ValidationResult($"{displayName} can contain only letters and spaces.");

            return ValidationResult.Success;
        }
    }

}

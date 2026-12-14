using System;
using System.ComponentModel.DataAnnotations;

namespace _33241026156_PhamDucTai.Validation
{
    public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime dt)
            {
                if (dt >= DateTime.UtcNow)
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult(ErrorMessage ?? "Dữ liệu ngày phải lớn hơn ngày hôm nay");
        }
    }
}

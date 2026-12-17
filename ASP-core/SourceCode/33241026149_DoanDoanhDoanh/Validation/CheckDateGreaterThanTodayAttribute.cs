using System.ComponentModel.DataAnnotations;

namespace _33241026149_DoanDoanhDoanh.Validation
{
    public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime dt && dt.Date <= DateTime.Today)
            {
                return new ValidationResult(ErrorMessage ?? "Ngày phát hành phải lớn hơn ngày hiện tại.");
            }
            return ValidationResult.Success;
        }
    }
}

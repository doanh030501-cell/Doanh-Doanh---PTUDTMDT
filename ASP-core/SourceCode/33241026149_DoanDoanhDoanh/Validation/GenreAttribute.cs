using System.ComponentModel.DataAnnotations;

namespace _33241026149_DoanDoanhDoanh.Validation
{
    public class GenreAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || (value is int id && id <= 0))
            {
                return new ValidationResult(ErrorMessage ?? "Vui lòng chọn thể loại hợp lệ.");
            }
            return ValidationResult.Success;
        }
    }
}

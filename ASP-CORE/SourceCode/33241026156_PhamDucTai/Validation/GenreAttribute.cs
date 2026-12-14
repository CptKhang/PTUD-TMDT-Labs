using System.ComponentModel.DataAnnotations;
using System.Linq;
using _33241026156_PhamDucTai.Data;

namespace _33241026156_PhamDucTai.Validation
{
    public class GenreAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            if (!int.TryParse(value.ToString(), out int genreId))
            {
                return new ValidationResult(ErrorMessage ?? "Mã thể loại phải là số nguyên hợp lệ");
            }

            var _context = validationContext.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
            if (_context == null)
            {
                return ValidationResult.Success;
            }

            var exists = _context.Genres.Any(g => g.ID == genreId);
            if (!exists)
            {
                return new ValidationResult(ErrorMessage ?? "Thể loại không tồn tại trong hệ thống");
            }

            return ValidationResult.Success;
        }
    }
}

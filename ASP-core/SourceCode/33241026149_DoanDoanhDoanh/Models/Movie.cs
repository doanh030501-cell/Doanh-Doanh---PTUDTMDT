using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using _33241026149_DoanDoanhDoanh.Validation;

namespace _33241026149_DoanDoanhDoanh.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Tên sản phẩm")]
        public string Title { get; set; }

        [Display(Name = "Ngày phát hành")]
        [DataType(DataType.Date)]
        [CheckDateGreaterThanToday(ErrorMessage = "Ngày phát hành phải lớn hơn hôm nay")]
        public DateTime ReleaseDate { get; set; }

        [Range(5000, 100000000, ErrorMessage = "Giá phải từ 5.000 trở lên")]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Giá bán")]
        public decimal Price { get; set; }

        [Display(Name = "Đánh giá")]
        public string Rating { get; set; }

        [Display(Name = "Hình ảnh")]
        public string ImagePath { get; set; }

        [Display(Name = "Thể loại")]
        [Genre(ErrorMessage = "Vui lòng chọn thể loại")]
        public int GenreId { get; set; }

        [ForeignKey("GenreId")]
        public Genre Genre { get; set; }
    }
}

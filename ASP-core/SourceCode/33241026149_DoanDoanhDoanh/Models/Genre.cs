using System.ComponentModel.DataAnnotations;

namespace _33241026149_DoanDoanhDoanh.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên thể loại không được để trống")]
        [Display(Name = "Thể loại")]
        public string Name { get; set; }

        public ICollection<Movie> Movies { get; set; }
    }
}

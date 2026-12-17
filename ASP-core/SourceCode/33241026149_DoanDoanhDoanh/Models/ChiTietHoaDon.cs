using System.ComponentModel.DataAnnotations.Schema;

namespace _33241026149_DoanDoanhDoanh.Models
{
    public class ChiTietHoaDon
    {
        public int Id { get; set; }

        public int HoaDonId { get; set; }
        [ForeignKey("HoaDonId")]
        public HoaDon HoaDon { get; set; }

        public int MovieId { get; set; }
        [ForeignKey("MovieId")]
        public Movie Movie { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal UnitPrice { get; set; }
    }
}

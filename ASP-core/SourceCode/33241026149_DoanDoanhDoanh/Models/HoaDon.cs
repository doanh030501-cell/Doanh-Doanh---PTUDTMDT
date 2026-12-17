using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _33241026149_DoanDoanhDoanh.Models
{
    public class HoaDon
    {
        public int Id { get; set; }

        [Display(Name = "Ngày đặt")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Display(Name = "Tên khách hàng")]
        public string CustomerName { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Tổng tiền")]
        public decimal TotalAmount { get; set; }

        public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }
}

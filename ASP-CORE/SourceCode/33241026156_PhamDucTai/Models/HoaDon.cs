using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _33241026156_PhamDucTai.Models
{
    public class HoaDon
    {
        [Key]
        [Display(Name = "Mã hóa đơn")]
        public int MaHoaDon { get; set; }

        public virtual IList<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Tổng tiền")]
        [DisplayFormat(DataFormatString = "{0:0,000}")]
        public decimal TongTien { get; set; }

        [Display(Name = "Ngày lập")]
        public DateTime NgayLap { get; set; } = DateTime.Now;

        [Display(Name = "Mã khách hàng")]
        public string MaKhachHang { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _33241026156_PhamDucTai.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public int MaChiTietHoaDon { get; set; }

        [ForeignKey("HoaDonObj")]
        public int MaHoaDon { get; set; }

        public virtual HoaDon HoaDonObj { get; set; }

        [ForeignKey("MovieObj")]
        public int MaMovie { get; set; }

        public virtual Movie MovieObj { get; set; }

        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }
    }
}

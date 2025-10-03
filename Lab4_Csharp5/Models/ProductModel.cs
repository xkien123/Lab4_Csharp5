using System.ComponentModel.DataAnnotations;

namespace Lab4_Csharp5.Models
{
    public class ProductModel
    {
        public int? Id { get; set; }
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm tối đa 100 ký tự")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Giá sản phẩm là bắt buộc")]
        [Range(1000, 100000000, ErrorMessage = "Giá phải nằm trong khoảng từ 1.000 đến 100.000.000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn hình ảnh")]
        public string HinhAnh { get; set; }

        public string CreatedBy { get; set; }
    }
}

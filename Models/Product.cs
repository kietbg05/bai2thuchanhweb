using System.ComponentModel.DataAnnotations;

namespace Bai2_ASPNetCoreMVC.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(100, ErrorMessage = "Tên không quá 100 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 10000.00, ErrorMessage = "Giá phải từ 0.01 đến 10,000")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        // Bổ sung upload ảnh (mục 2.3.4)
        [Display(Name = "Hình đại diện")]
        public string? ImageUrl { get; set; }

        public List<string>? ImageUrls { get; set; }
    }
}

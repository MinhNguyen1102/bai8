using System.ComponentModel.DataAnnotations;

namespace Bai8.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Images { get; set; }

        public List<string> GetImageList()
        {
            if (string.IsNullOrEmpty(Images))
                return new List<string>();
            return Images.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();
        }
    }

    public class BookCreateViewModel
    {
        [Required(ErrorMessage = "Không được để trống")]
        [Display(Name = "Tên sách")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Không được để trống")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [Display(Name = "Hình ảnh sách")]
        public List<IFormFile>? ImageFiles { get; set; }
    }

    public class BookEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Không được để trống")]
        [Display(Name = "Tên sách")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Không được để trống")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        public string? ExistingImages { get; set; }
        public List<string>? ImagesToDelete { get; set; }

        [Display(Name = "Thêm hình ảnh mới")]
        public List<IFormFile>? ImageFiles { get; set; }

        public List<string> GetExistingImageList()
        {
            if (string.IsNullOrEmpty(ExistingImages))
                return new List<string>();
            return ExistingImages.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();
        }
    }
}

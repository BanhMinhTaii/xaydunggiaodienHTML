using System.ComponentModel.DataAnnotations;

namespace BookApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tác giả không được để trống")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thể loại không được để trống")]
        public string Genre { get; set; } = string.Empty;

        [Range(1, double.MaxValue, ErrorMessage = "Giá sách phải lớn hơn 0")]
        public decimal Price { get; set; }
    }
}

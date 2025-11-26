using System.ComponentModel.DataAnnotations;

namespace LearningDotnet.BookFeature.Dto
{
    public class UpdateBookDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot be more than 100 characters")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Title is required")]
        [StringLength(80, ErrorMessage = "Title cannot be more than 100 characters")]
        public string Author { get; set; } = "";

        [Required(ErrorMessage = "Title is required")]
        [Range(1500, 2025, ErrorMessage = "Year published must be between 1500 and 2050")]
        public int YearPublished { get; set; }
    }
}
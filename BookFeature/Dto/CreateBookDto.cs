namespace LearningDotnet.BookFeature.Dto
{
    public class CreateBookDto
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int YearPublished { get; set; }
    }
}
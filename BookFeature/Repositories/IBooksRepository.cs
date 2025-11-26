using LearningDotnet.BookFeature.Models;

namespace LearningDotnet.BookFeature.Reposiotries
{
    public interface IBookRepository
    {
        Task<Book> AddAsync(Book book);
        Task<Book?> GetByIdAsync(int id);
        Task<IEnumerable<Book>> GetAllAsync(int page = 1, int limit = 20);
        Task<Book?> UpdateAsync(Book book);
        Task<bool> DeleteAsync(int id);
    }
}
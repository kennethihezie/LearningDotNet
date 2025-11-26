using LearningDotnet.BookFeature.Dto;
using LearningDotnet.BookFeature.Models;

namespace LearningDotnet.BookFeature.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetBooks();
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book> CreateBookAsync(CreateBookDto book);
        Task<Book?> UpdateBookAsync(int id, UpdateBookDto book);
        Task<bool> DeleteBookAsync(int id);
    }
}
using LearningDotnet.BookFeature.Dto;
using LearningDotnet.BookFeature.Models;
using LearningDotnet.BookFeature.Reposiotries;

namespace LearningDotnet.BookFeature.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<IEnumerable<Book>> GetBooks()
        {
            return await _bookRepository.GetAllAsync(page: 1, limit: 20);
        }
        
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<Book> CreateBookAsync(CreateBookDto dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                YearPublished = dto.YearPublished
            };

            return await _bookRepository.AddAsync(book);
        }

        public async Task<Book?> UpdateBookAsync(int id, UpdateBookDto dto)
        {

            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return null;

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.YearPublished = dto.YearPublished;

            return await _bookRepository.UpdateAsync(book);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            return await _bookRepository.DeleteAsync(id);
        }
    }
}
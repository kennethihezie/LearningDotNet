
using LearningDotnet.BookFeature.Models;
using LearningDotnet.Data;
using Microsoft.EntityFrameworkCore;

namespace LearningDotnet.BookFeature.Reposiotries
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _db;
        public BookRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Book> AddAsync(Book book)
        {
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return book;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return false;

            _db.Books.Remove(book);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _db.Books.FindAsync(id);
        }

        public async Task<IEnumerable<Book>> GetAllAsync(int page = 1, int limit = 20)
        {
            // Added pagination
            return await _db.Books.Skip((page - 1) * limit).Take(limit).AsNoTracking().ToListAsync();
        }

        public async Task<Book?> UpdateAsync(Book book)
        {
            _db.Books.Update(book);
            await _db.SaveChangesAsync();
            return book;
        }
    }
}
using BookApp.Models;

namespace BookApp.Services
{
    public interface IBookService
    {
        List<Book> GetAll();
        Book? GetById(int id);
        Book? GetByTitle(string title);
        void Add(Book book);
        void Update(Book book);
        bool RemoveByName(string title);
    }
}

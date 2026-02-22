using BookApp.Models;

namespace BookApp.Services
{
    public class BookService : IBookService
    {
        private static readonly List<Book> _books = new()
        {
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Price = 20.50m }
        };
        private static int _nextId = 2;

        public List<Book> GetAll() => _books.ToList();

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public Book? GetByTitle(string title) => _books.FirstOrDefault(b =>
            string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));

        public void Add(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
        }

        public void Update(Book book)
        {
            var existing = GetById(book.Id);
            if (existing == null) return;
            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Price = book.Price;
        }

        public bool RemoveByName(string title)
        {
            var book = GetByTitle(title);
            if (book == null) return false;
            _books.Remove(book);
            return true;
        }
    }
}

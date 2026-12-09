using FluentAssertions;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class ErrorProperties
    {
        // P8 · Без винятків - перевірка конструктора
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public FsCheck.Property Creating_book_with_less_than_one_copy_throws(string isbn, int copies)
        {
            bool applicable = copies < 1;
            bool ok = true;

            if (applicable)
            {
                Action act = () => new Book(isbn, "Test Book", copies);
                act.Should().Throw<ArgumentException>()
                   .WithMessage("Copies must be > 0");
            }

            return ok.When(applicable);
        }

        // P8 · Без винятків - перевірка Book.Borrow
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Borrowing_when_no_copies_available_throws(Book book)
        {
            for (int i = 0; i < book.TotalCopies; i++)
            {
                book.Borrow();
            }

            Action act = () => book.Borrow();
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("No copies available");
        }

        // P8 · Без винятків - перевірка Book.Return
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Returning_when_all_copies_already_returned_throws(Book book)
        {
            Action act = () => book.Return();
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("All copies already returned");
        }

        // P8 · Без винятків - перевірка LibraryService.ReturnBook
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Returning_book_not_borrowed_by_user_throws(Book book, User user)
        {
            var repo = new InMemoryLibraryRepository();
            var service = new LibraryService(repo);
            repo.AddBook(book);
            repo.AddUser(user);

            Action act = () => service.ReturnBook(user.Id, book.Isbn);
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("User did not borrow this book");
        }
    }
}
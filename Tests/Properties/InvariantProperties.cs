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
    public class InvariantProperties
    {
        // P2 · Інваріант (невдала дія не міняє стан)
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Failed_borrow_leaves_user_without_the_book(Book book, User first, User second)
        {
            var oneCopyBook = new Book(book.Isbn, book.Title, 1);
            var repo = new InMemoryLibraryRepository();
            var service = new LibraryService(repo);
            repo.AddBook(oneCopyBook);
            repo.AddUser(first);
            repo.AddUser(second);

            service.BorrowBook(first.Id, oneCopyBook.Isbn);

            Action act = () => service.BorrowBook(second.Id, oneCopyBook.Isbn);
            act.Should().ThrowExactly<InvalidOperationException>()
               .WithMessage("No copies available");

            second.BorrowedIsbns.Should().BeEmpty();
        }

        // P2 · Інваріант
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Available_copies_always_stay_within_bounds(Book book, User[] users)
        {
            var repo = new InMemoryLibraryRepository();
            var service = new LibraryService(repo);
            repo.AddBook(book);

            var borrowers = users.Take(book.TotalCopies).ToList();

            foreach (var user in borrowers)
            {
                repo.AddUser(user);
                service.BorrowBook(user.Id, book.Isbn);
                book.AvailableCopies.Should().BeInRange(0, book.TotalCopies);
            }

            foreach (var user in borrowers)
            {
                service.ReturnBook(user.Id, book.Isbn);
                book.AvailableCopies.Should().BeInRange(0, book.TotalCopies);
            }

            book.AvailableCopies.Should().Be(book.TotalCopies);
        }

        // P7 · Легко перевірити
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Available_plus_borrowed_copies_equals_total(Book book, User[] users)
        {
            var repo = new InMemoryLibraryRepository();
            var service = new LibraryService(repo);
            repo.AddBook(book);

            var borrowers = users.Take(book.TotalCopies).ToList();

            foreach (var user in borrowers)
            {
                repo.AddUser(user);
                service.BorrowBook(user.Id, book.Isbn);
            }

            int borrowedCopies = borrowers.Sum(u => u.BorrowedIsbns.Count);

            (book.AvailableCopies + borrowedCopies).Should().Be(book.TotalCopies);
        }
    }
}
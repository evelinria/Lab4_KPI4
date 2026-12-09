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
    public class UserProperties
    {
        // P1 · Туди й назад
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Service_borrow_and_return_restores_user_and_book_state(Book book, User user)
        {
            int initialAvailable = book.AvailableCopies;
            int initialUserBooks = user.BorrowedIsbns.Count;

            var repo = new InMemoryLibraryRepository();
            var service = new LibraryService(repo);
            repo.AddBook(book);
            repo.AddUser(user);

            service.BorrowBook(user.Id, book.Isbn);
            user.BorrowedIsbns.Should().Contain(book.Isbn);

            service.ReturnBook(user.Id, book.Isbn);

            book.AvailableCopies.Should().Be(initialAvailable);
            user.BorrowedIsbns.Count.Should().Be(initialUserBooks);
            user.BorrowedIsbns.Should().NotContain(book.Isbn);
        }

        // P4 · Різні шляхи
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public FsCheck.Property Borrowing_order_between_two_users_does_not_affect_book(Book book, User user1, User user2)
        {
            bool applicable = book.TotalCopies >= 2;
            bool ok = true;

            if (applicable)
            {
                //шлях 1: user1 -> user2
                var bookPath1 = new Book(book.Isbn, book.Title, book.TotalCopies);
                var u1_p1 = new User(user1.Name);
                var u2_p1 = new User(user2.Name);
                var repo1 = new InMemoryLibraryRepository();
                var service1 = new LibraryService(repo1);
                repo1.AddBook(bookPath1);
                repo1.AddUser(u1_p1);
                repo1.AddUser(u2_p1);

                service1.BorrowBook(u1_p1.Id, bookPath1.Isbn);
                service1.BorrowBook(u2_p1.Id, bookPath1.Isbn);

                //шлях 2: user2 -> user1
                var bookPath2 = new Book(book.Isbn, book.Title, book.TotalCopies);
                var u1_p2 = new User(user1.Name);
                var u2_p2 = new User(user2.Name);
                var repo2 = new InMemoryLibraryRepository();
                var service2 = new LibraryService(repo2);
                repo2.AddBook(bookPath2);
                repo2.AddUser(u1_p2);
                repo2.AddUser(u2_p2);

                service2.BorrowBook(u2_p2.Id, bookPath2.Isbn);
                service2.BorrowBook(u1_p2.Id, bookPath2.Isbn);

                ok = bookPath1.AvailableCopies == bookPath2.AvailableCopies
                    && u1_p1.BorrowedIsbns.Contains(book.Isbn)
                    && u2_p1.BorrowedIsbns.Contains(book.Isbn)
                    && u1_p2.BorrowedIsbns.Contains(book.Isbn)
                    && u2_p2.BorrowedIsbns.Contains(book.Isbn);
            }

            return ok.When(applicable);
        }

        // P5 · Оракул
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Service_borrow_matches_direct_book_borrow(Book book, User user)
        {
            //виконання через сервіс
            var bookViaService = new Book(book.Isbn, book.Title, book.TotalCopies);
            var repo = new InMemoryLibraryRepository();
            var service = new LibraryService(repo);
            repo.AddBook(bookViaService);
            repo.AddUser(user);

            service.BorrowBook(user.Id, bookViaService.Isbn);

            //оракул - прямий виклик методу домену
            var bookDirect = new Book(book.Isbn, book.Title, book.TotalCopies);
            bookDirect.Borrow();

            bookViaService.AvailableCopies.Should().Be(bookDirect.AvailableCopies);
        }
    }
}
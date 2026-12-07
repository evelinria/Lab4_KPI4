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
        // P2 Інваріант
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void New_book_has_all_copies_available(Book book)
        {
            book.TotalCopies.Should().BeGreaterThanOrEqualTo(1);
            book.AvailableCopies.Should().Be(book.TotalCopies);
        }

        // P2 Інваріант
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Available_copies_always_stay_within_bounds(Book book, User[] users)
        {
            var repo = new InMemoryLibraryRepository();
            var service = new LibraryService(repo);
            repo.AddBook(book);

            foreach (var user in users)
            {
                repo.AddUser(user);
                if (book.AvailableCopies > 0)
                {
                    service.BorrowBook(user.Id, book.Isbn);
                }
            }

            book.AvailableCopies.Should().BeInRange(0, book.TotalCopies);

            foreach (var user in users)
            {
                if (user.BorrowedIsbns.Contains(book.Isbn))
                {
                    service.ReturnBook(user.Id, book.Isbn);
                }
            }

            book.AvailableCopies.Should().BeInRange(0, book.TotalCopies);
        }

        // P7 Легко перевірити
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Available_plus_borrowed_copies_equals_total(Book book, User[] users)
        {
            var repo = new InMemoryLibraryRepository();
            var service = new LibraryService(repo);
            repo.AddBook(book);

            foreach (var user in users)
            {
                repo.AddUser(user);
                if (book.AvailableCopies > 0)
                {
                    service.BorrowBook(user.Id, book.Isbn);
                }
            }

            int borrowedCopies = 0;
            foreach (var user in users)
            {
                foreach (var isbn in user.BorrowedIsbns)
                {
                    if (isbn == book.Isbn)
                    {
                        borrowedCopies++;
                    }
                }
            }

            (book.AvailableCopies + borrowedCopies).Should().Be(book.TotalCopies);
        }
    }
}
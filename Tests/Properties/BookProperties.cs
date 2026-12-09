using FluentAssertions;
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
    public class BookProperties
    {
        // P1 · Туди й назад
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Borrow_then_return_on_book_restores_available_copies(Book book)
        {
            int initialCopies = book.AvailableCopies;

            book.Borrow();
            book.Return();

            book.AvailableCopies.Should().Be(initialCopies);
        }

        // P8 · Без винятків
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Borrow_with_available_copies_does_not_throw(Book book)
        {
            Action act = () => book.Borrow();
            act.Should().NotThrow();
        }
    }
}

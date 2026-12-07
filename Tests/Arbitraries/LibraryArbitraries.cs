using FsCheck;
using FsCheck.Fluent;
using Library_Book_Borrowing_System.Domain;

namespace Library_Book_Borrowing_System.Tests.Arbitraries
{
    public static class LibraryArbitraries
    {
        // ISBN: рядок з 10 або 13 цифр (Gen.OneOf двох генераторів).
        public static Arbitrary<string> Isbn()
        {
            var digitGen = Gen.Choose(0, 9);

            var isbn10Gen = Gen.ArrayOf(digitGen, 10)
                               .Select(digits => string.Concat(digits));

            var isbn13Gen = Gen.ArrayOf(digitGen, 13)
                               .Select(digits => string.Concat(digits));

            var gen = Gen.OneOf(isbn10Gen, isbn13Gen);
            return Arb.From(gen);
        }

        // Назва книги: Gen.Elements(...) з кількох назв.
        private static Gen<string> Title()
        {
            return Gen.Elements(
                "Clean Code",
                "Refactoring",
                "Domain-Driven Design",
                "CLR via C#",
                "The Pragmatic Programmer",
                "Design Patterns"
            );
        }

        // Book: використайте Isbn().Generator і Title(); кількість копій >= 1
        // (конструктор кидає ArgumentException для 0). Включіть граничний випадок 1.
        public static Arbitrary<Book> Book()
        {
            // Беремо 1, або число від 2 до 10
            var copiesGen = Gen.OneOf(
                Gen.Constant(1),
                Gen.Choose(2, 10)
            );

            var gen = from isbn in Isbn().Generator
                      from title in Title()
                      from copies in copiesGen
                      select new Book(isbn, title, copies);

            return Arb.From(gen);
        }

        // User: Id генерується автоматично (Guid), від генератора потрібне лише ім'я.
        public static Arbitrary<User> User()
        {
            var nameGen = Gen.Elements(
                 "Олена Коваль",
                 "Іван Петренко",
                 "Марія Сидоренко",
                 "Олег Бондар",
                 "Анна Ткаченко",
                 "Дмитро Шевченко"
             );

            var gen = from name in nameGen
                      select new User(name);

            return Arb.From(gen);
        }
    }
}
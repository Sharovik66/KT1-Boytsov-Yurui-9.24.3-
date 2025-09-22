namespace KT1
{
    Internal class Reader : Person
    {
        public Reader(string firstName, string LastName, int age) : base(firstName, lastName,age)

        public void ReadBook(Library library,string bookTitle)
        {
            if (library.Books.Contains(bookTitle))
            {
                Console.WriteLine($"Reader{FirstName} {LastName} прочитал книгу {bookTitle}");
            }
            else
            {
                Console.WriteLine($"Книга {bookTitle} не найдена");
            }
        }
    }
}
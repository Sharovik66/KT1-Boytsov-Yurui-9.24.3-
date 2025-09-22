namespace KT1
{
    Internal class Building
    {
        private string _address;
        private string _books;

        public string Address => _address;
        public string Books => _books;
        
        public Building(string address, string books)
        {
            _address = address;
            _books = books;
        }
        protected string GenerateInfo()
        {
            return $"Адрес книги{_address}\n" +
            $"Название книги{_books}\n";
        }

        public void ShowInfo()
        {
            Console.WriteLine(GenerateInfo());
        }
    }

}
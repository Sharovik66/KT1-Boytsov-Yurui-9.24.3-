namespace KT1
{
    Internal class Library : Building
    {
        public IReadOnlyList<string> Books{get {return_books.AsReadOnly();}}
        
        public Library(string address, List<string> books) : base(address)
        {
            _books = new List<string>(books);
        }
    }
}
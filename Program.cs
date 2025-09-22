namespace KT1
{
    Internal class Person
    {
        private string _firstName;
        private string _lastName;
        private int _age;

        public string FirstName => _firstName;
        public string LastName => _lastName;
        public int Age => _age;

        public Person(string firstName, string lastName, int age)
        {
            if (age < 0)
            throw new ArgumentException ("Возраст не может быть меньше 0");
            
            _firstName = firstName;
            _lastName = lastName;
            _age = age;
        }

        protected string GenerateInfo()
        {
            return $"Мое имя{_firstName}\n" +
            $"Моя фамилия{_lastName}\n" +
            $"Полных лет{_age}\n";
        }

        public void ShowInfo()
        {
            Console.WriteLine(GenerateInfo());
        }


    }
    
}
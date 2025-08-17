namespace CsharpFundamentals.Domains.Entity
{
    public class Person
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public DateOnly BirthDate { get; set; }
        public bool IsActive { get; set; }

        public Person(long id, string name, string surname, string email, DateOnly birthDate, bool isActive)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Email = email;
            BirthDate = birthDate;
            IsActive = isActive;
        }
    }
}

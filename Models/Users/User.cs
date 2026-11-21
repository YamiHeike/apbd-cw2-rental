using Rental.Enums;

namespace Rental.Models.Users
{
    public class User(string firstName, string lastName, string login, UserRole role)
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string FirstName { get; } = firstName;
        public string LastName { get; } = lastName;
        public string Login { get; } = login;
        public UserRole Role { get; } = role;
        public int RentalLimit => Role switch
        {
            UserRole.Student => 2,
            UserRole.Employee => 5,
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}
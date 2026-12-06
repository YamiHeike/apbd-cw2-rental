using Rental.Enums;
using Rental.Models.Users;
using Rental.Repositories.Interfaces;

namespace Rental.Repositories.InMemory
{
    public class UserRepository(Dictionary<Guid, User> users) : IUserRepository
    {
        private readonly Dictionary<Guid, User> Users = new(users);

        public void Add(User user)
        {
            Users.Add(user.Id, user);
        }

        public bool ExistsByLogin(string login)
        {
            return Users.Values.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<User> GetAll()
        {
            return Users.Values;
        }

        public User? GetById(Guid userId)
        {
            return Users.TryGetValue(userId, out var user) ? user : null;
        }

        public long CountByRole(UserRole role)
        {
            return Users.Values.Count(u => u.Role == role);
        }

        public void Update(User user)
        {
            if(!Users.ContainsKey(user.Id))
            {
                throw new KeyNotFoundException($"User with ID {user.Id} not found.");
            }
            Users[user.Id] = user;
        }
    }
}
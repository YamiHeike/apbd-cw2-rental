using Rental.Enums;
using Rental.Models.Users;
using Rental.Repositories.Interfaces;

namespace Rental.Services
{
    public class UserService(IUserRepository userRepository)
    {
        private readonly IUserRepository _userRepository = userRepository;

        public User? GetById(Guid userId)
        {
            return _userRepository.GetById(userId);
        }

        public void AddUser(User user)
        {
            ValidateNewUser(user);
            _userRepository.Add(user);
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _userRepository.GetAll();
        }

        public long CountByRole(UserRole role)
        {
            return _userRepository.CountByRole(role);
        }

        private void ValidateNewUser(User user)
        {
            ArgumentNullException.ThrowIfNull(user, nameof(user));
            if (string.IsNullOrWhiteSpace(user.Login))
            {
                throw new ArgumentException("Login cannot be empty.", nameof(user));
            }
            if(_userRepository.ExistsByLogin(user.Login))
            {
                throw new InvalidOperationException($"User with login '{user.Login}' already exists.");
            }
        }
    }
}
using Rental.Models.Users;

namespace Rental.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User? GetById(Guid userId);
        IEnumerable<User> GetAll();
        void Add(User user);
        bool ExistsByLogin(string login);
    }
}
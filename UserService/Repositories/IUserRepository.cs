public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email);
    Task<User> CreateUserAsync(string name, string email, string passwordHash, string role);
    Task<User?> GetByCredentialsAsync(string email, string password);
    User? GetByEmail(string email);
}

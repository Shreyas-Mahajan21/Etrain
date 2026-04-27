using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly UserDbContext _context;

    public UserRepository(UserDbContext context) => _context = context;

    public async Task<bool> EmailExistsAsync(string email) =>
        await _context.Userss.AnyAsync(u => u.Email == email);

    public async Task<User> CreateUserAsync(string name, string email, string passwordHash, string role)
    {
        var user = new User { Name = name, Email = email, Password = passwordHash, Role = role };
        _context.Userss.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetByCredentialsAsync(string email, string password) =>
        await _context.Userss.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

    public User? GetByEmail(string email) =>
        _context.Userss.FirstOrDefault(u => u.Email == email);
}

using Online_Shop_RESTfull_API.Model;
using Microsoft.EntityFrameworkCore;

namespace Online_Shop_RESTfull_API.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByEmail(string email)
        {
            var user = await _context.User.FirstOrDefaultAsync(u => u.UserEmail == email);
            return user ?? throw new Exception("User not found.");
        }

        public async Task<bool> UserExists(string email)
        {
            return await _context.User.AnyAsync(u => u.UserEmail == email);
        }

        public async Task AddUser(User user)
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();
        }
    }
}

using Microsoft.EntityFrameworkCore;

namespace KidzplaygroundAPI.DAL
{
    public class UserManager
    {
        private readonly MyDbContext _dbContext;

        public UserManager(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<List<Models.User>> GetUsers()
        {
            return await _dbContext.Users.ToListAsync();
        }
    }

    
}

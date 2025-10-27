using KidzplaygroundAPI.DAL;
using KidzplaygroundAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KidzplaygroundAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserManager _user;

        public UserController(UserManager user)
        {
            _user = user;
        }

        [HttpGet]
        public async Task<IEnumerable<User>>GetUsersAsync()
        {
            var user = await _user.GetUsers();
            return user;
        }
    }
}

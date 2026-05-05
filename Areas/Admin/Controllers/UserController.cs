using BooksSpring2026.Data;
using Microsoft.AspNetCore.Mvc;

namespace BooksSpring2026.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin")]
    public class UserController : Controller
    {
        private readonly BooksDbContext _dbContext;
        private readonly UserManager<IdentityUser> _userManager;

        public UserController(BooksDbContext dbContext, UserManager<IdentityUser> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }



        public IActionResult Index()
        {
            List<ApplicationUser> userList = _dbContext.ApplicationUsers.ToList();
            
            var allRoles = _dbContext.Roles.ToList();
            var userRoles = _dbContext.UserRoles.ToList();

            foreach(var user in userList)
            {
                var roleId = userRoles.Find(ur => ur.UserId == user.Id).RoleId;

                var roleName = allRoles.Find(r => r.Id == roleId).Name;

                user.RoleName = roleName; 

            }

            return View();
        }
    }
}

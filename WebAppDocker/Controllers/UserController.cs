using DAL;
using Microsoft.AspNetCore.Mvc;

namespace WebAppDocker.Controllers
{
    public class UserController : Controller
    {
        AppDbContext _db;
        public UserController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var users = _db.Users.ToList();
            return View(users);
        }
    }
}

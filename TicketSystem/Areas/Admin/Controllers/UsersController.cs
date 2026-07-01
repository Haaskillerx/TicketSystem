using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketSystem.Data.Data;
using TicketSystem.Models.Identity;
using TicketSystem.Models.ViewModels;

namespace TicketSystem.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class UsersController : Controller
    {

        private readonly ILogger<UsersController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _configuration;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(ILogger<UsersController> logger, ApplicationDbContext db, IConfiguration configuration,
            UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _db = db;
            _configuration = configuration;
            _userManager = userManager;
        }


        public IActionResult Index()
        {
            //Opcion 1: Obtener todos los usuarios
            //return View(_contenedorTrabajo.Usuario.GetAll());


            //Opcion 2: Obtener todos los usuarios menos el logeado.
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var usuarioActual = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);


            if (usuarioActual == null)
            {
                return Unauthorized();
            }

            //Obtain all users except the actualUser
            var usuarios = _db.Users
           .Where(u => u.Id != usuarioActual.Value)
           .ToList();


            return View(usuarios);

            // return View(_contenedorTrabajo.Usuario.GetAll(u => u.Id != usuarioActual.Value));


        }

        [HttpGet]
        public IActionResult BloquearUsuario(string idUsuario)
        {
            if (string.IsNullOrEmpty(idUsuario))
            {
                return NotFound();
            }

            var usuarioDesdeBd = _db.ApplicationUsers.FirstOrDefault(u => u.Id == idUsuario);

            if (usuarioDesdeBd == null)
            {
                return NotFound();
            }

            // Block User for Long Time (Lockout table field)
            usuarioDesdeBd.LockoutEnd = DateTime.Now.AddYears(1000);
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));

        }

        public IActionResult DesbloquearUsuario(string idUsuario)
        {
            if (string.IsNullOrEmpty(idUsuario))
            {
                return NotFound();
            }

            var usuarioDesdeBd = _db.ApplicationUsers.FirstOrDefault(u => u.Id == idUsuario);

            if (usuarioDesdeBd == null)
            {
                return NotFound();
            }

            // Desbloquear el usuario (quitar el Lockout)
            usuarioDesdeBd.LockoutEnd = null;
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));

        }












        #region users 

        [HttpGet]
        public async Task<IActionResult> GetUsers(bool showInactive = false)
        {
                var query = _db.Users
                .Include(u => u.Department)
                .AsNoTracking();

                if (showInactive)
                {
                query = query.Where(u => !u.IsActive);
                }
                else
                {
                //
                query = query.Where(u => u.IsActive);
                }


                var users = await query
                .OrderBy(u => u.CreatedDate)
                .ToListAsync();

                return PartialView("_UserList", users);
        }





        //EDIT
        [HttpGet]
        public async Task<IActionResult> Register(string? id)
        {
            return RedirectToPage("/Account/Register", new { area = "Identity", id = id });
        }

        
        //Delete - Deactivate
        
        [HttpPost]
        public async Task<IActionResult> Deactivate(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return Json(new { success = false, message = "User not found" });
            }

            user.IsActive = false;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return Json(new
                {
                    success = false,
                    message = string.Join(", ", result.Errors.Select(e => e.Description))
                });
            }

            return Json(new
            {
                success = true,
                message = "Usuario desactivado correctamente"
            });
        }



        #endregion









        //END
    }
}

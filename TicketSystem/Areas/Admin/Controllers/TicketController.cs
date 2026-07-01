using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketSystem.Data.Data;
using TicketSystem.Models.Identity;
using TicketSystem.Models.Models;
using TicketSystem.Models.Tickets;
using TicketSystem.Models.ViewModels;
using TicketSystem.Models.ViewModels.TicketViewModels;
using static System.Runtime.InteropServices.JavaScript.JSType;




namespace TicketSystem.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class TicketController : Controller
    {

        private readonly ILogger<UsersController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _configuration;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketController(ILogger<UsersController> logger, ApplicationDbContext db, IConfiguration configuration,
            UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _db = db;
            _configuration = configuration;
            _userManager = userManager;
        }



        // GET: TicketController
        public async Task<IActionResult> Index()
        {
            return View(new List<Ticket>());

            /*
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var usuarioActual = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);


            if (usuarioActual == null)
            {
                return Unauthorized();
            }

            var userId = usuarioActual.Value;


            var tickets = await _db.Tickets
                .Include(t => t.TicketStatus)
                .Include(t => t.TicketPriority)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .Include(t => t.TicketCategory)
                .Include(t => t.Department)
                .Where(t => t.AssignedToId == userId)
                .ToListAsync(); // TICKETS


            return View(tickets);
            */
        }

        [HttpGet]
        public async Task<IActionResult> GetAssignedOpenTickets(int status)
        {
            //getUser
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
            

            if (userId == null)
                return Unauthorized();

            //OpenTickets Filtered by Department
            var query = _db.Tickets
                .Include(t => t.TicketStatus)
                .Include(t => t.TicketPriority)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .Include(t => t.TicketCategory)
                .Include(t => t.Department)
                .AsNoTracking()
                .Where(t => t.AssignedToId == userId 
                && t.DepartmentId == user.DepartmentId
                && t.StatusId == status // OPEN
                );



            var tickets = await query
                .OrderBy(t => t.CreatedAt)
                .Select(t => new
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.TicketStatus.Name,
                    Priority = t.TicketPriority.Name,
                    Department = t.Department.Name,
                    CreatedBy = t.CreatedBy.FirstName + " " + t.CreatedBy.LastName,
                    AssignedTo = t.AssignedTo.FirstName + " " + t.AssignedTo.LastName,
                    Category = t.TicketCategory.Name
                })
                .ToListAsync();

            return Json(new { data = tickets });
        }

        [HttpPost]
        public async Task<IActionResult> Close(int id)
        {
            return Json(new { success = true, message = "Ticket cerrado" });
        }














        /*****************************************
         * Create Ticket Region*/
        #region Create Ticket
        [HttpGet]
        public async Task<IActionResult> CreateTicket()
        {
            var vm = new CreateTicketVM();

            vm.StatusId = _db.TicketStatuses
            .Where(x => x.Name == "Open")
            .Select(x => x.Id)
            .FirstOrDefault();

            vm.Statuses = _db.TicketStatuses
                .Where(x=>x.Name == "Open"
                //||  x.Name == "In Progress"
                //|| x.Name == "Closed"
                )
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name,
                    Selected = x.Name == "Open"
                }).ToList();

            vm.Priorities = _db.TicketPriorities
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                }).ToList();

            vm.Departments = _db.Departments
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                }).ToList();


            vm.UserToAssigned = _db.ApplicationUsers
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.FirstName+" "+ x.LastName
                }).ToList();

            /*
            vm.Categories = _db.TicketCategories
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                }).ToList();
            */
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket(CreateTicketVM vm)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .Select(x => new
                    {
                        Field = x.Key,
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage)
                    });

                return BadRequest(new
                {
                    success = false,
                    errors
                });
            }

            var ticket = new Ticket
            {
                Title = vm.Title,
                Description = vm.Description,
                StatusId = vm.StatusId,
                PriorityId = vm.PriorityId,
                DepartmentId = vm.DepartmentId,
                CategoryId = vm.CategoryId,
                AssignedToId = vm.AssignedToId,

                CreatedAt = DateTime.Now,
                CreatedById = userId // normalmente User.FindFirstValue(ClaimTypes.NameIdentifier)
            };

            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Ticket created successfully."
            });

            //return RedirectToAction("Index");
        }


        //FILL CATEGORIES BY DEPARTMENT  && AssignedToUsers by Department
        [HttpGet]
        public async Task<IActionResult> GetCategoriesByDepartment(int idTicket, int departmentId)
        {
            //string iduser;
            //IF IS EDIT
            if(idTicket != 0)
            { /*
            var ticket = await _db.Tickets
            .Include(t => t.TicketStatus)
            .Include(t => t.TicketPriority)
            .Include(t => t.Department)
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo)
            .Include(t => t.Comments)
            .Include(t => t.Attachments)
            .Include(t => t.History)
            .FirstOrDefaultAsync(t => t.Id == idTicket);
                */
                //iduser = ticket.AssignedToId;
            }
            //Fill Categories
            var categories = _db.TicketCategories
                .Where(x => x.DepartmentId == departmentId)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                })
                .ToList();

            //Users filtered by department
            var users = _userManager.Users
            .Where(x => x.DepartmentId == departmentId)
            .Select(x => new
            {
                id = x.Id,
                text = x.FirstName + " " + x.LastName
            })
            .ToList();

            //return Json(categories, users);
            return Ok(new
            {
                categories,
                users
            });
        }





        #endregion
        /*****************************************
         * ENDS -> Create Ticket Region*/




        /*****************************************
         * STARTS -> Edit Ticket Region*/
        #region EDIT TICKET

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {

         var ticket = await _db.Tickets
        .Include(t => t.TicketStatus)
        .Include(t => t.TicketPriority)
        .Include(t => t.Department)
        .Include(t => t.CreatedBy)
        .Include(t => t.AssignedTo)
        .Include(t => t.Comments)
        .Include(t => t.Attachments)
        .Include(t => t.History)
        .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound();

            var vm = new TicketDetailsVM
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.TicketStatus?.Name,
                Priority = ticket.TicketPriority?.Name,
                Department = ticket.Department?.Name,
                CreatedBy = ticket.CreatedBy?.FirstName + " " + ticket.CreatedBy?.LastName,
                AssignedTo = ticket.AssignedTo?.FirstName + " " + ticket.AssignedTo?.LastName,
                CreatedAt = ticket.CreatedAt,

                //
                CreatedById = ticket.CreatedById,
                AssignedToId = ticket.AssignedToId,
                CategoryId = ticket.CategoryId,
                PriorityId = ticket.PriorityId,
                DepartmentId = ticket.DepartmentId,
                //

                Comments = ticket.Comments.ToList(),
                Attachments = ticket.Attachments.ToList(),
                History = ticket.History.ToList()
               
            };
            //Priorities
            vm.Priorities = await _db.TicketPriorities
                .Select(p => new SelectListItem
                {
                    Text = p.Name,
                    Value = p.Id.ToString()

                }).ToListAsync();

            //DEPARTAMENTOS
            // Obtener la lista de departamentos
            //vm.DepartmentId = ticket.DepartmentId;

            vm.Departments = await _db.Departments
                .Select( d => new SelectListItem
                {
                    Text = d.Name,
                    Value = d.Id.ToString()
                })
                .ToListAsync();

            //CATEGORIES
            vm.Categories = await _db.TicketCategories
                .Where(c => c.DepartmentId == ticket.DepartmentId)
                .Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToListAsync();

            //USERS
            vm.AssignedUsers = await _userManager.Users
                .Where(c => c.DepartmentId == ticket.DepartmentId)
                .Select(c => new SelectListItem
                {
                    Text = c.FirstName + " " + c.LastName,
                    Value = c.Id

                }).ToListAsync();





            return View(vm);
        }


        //UpdateTicketChanges
        [HttpPost]
        public async Task<IActionResult> UpdateTicket(UpdateTicketVM vm)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //Console.WriteLine($"Now: {DateTime.Now}");

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .Select(x => new
                    {
                        Field = x.Key,
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage)
                    });

                return BadRequest(new
                {
                    success = false,
                    errors
                });
            }

            var ticket = await _db.Tickets
            .Include(t => t.Department)
            .Include(t => t.TicketPriority)
            .Include(t => t.TicketCategory)
            .Include(t => t.AssignedTo)
            .FirstOrDefaultAsync(t => t.Id == vm.Id);

            if (ticket == null)
            {
                return NotFound();
            }

            //Update Data
            //ticket.CategoryId = vm.CategoryId;
            //ticket.AssignedToId = vm.AssignedToId;
            //ticket.DepartmentId = vm.DepartmentId;
            //ticket.PriorityId = vm.PriorityId;
            ticket.UpdatedAt = DateTime.UtcNow;

            //getdepartment
            var newDepartment = await _db.Departments
            .FirstOrDefaultAsync(d => d.Id == vm.DepartmentId);
            //getPriority
            var newPriority = await _db.TicketPriorities
            .FirstOrDefaultAsync(p => p.Id == vm.PriorityId);
            //getCategory
            var newCategory = await _db.TicketCategories
            .FirstOrDefaultAsync(c => c.Id == vm.CategoryId);
            //getNewAssignedUser
            var newAssignedUser = await _userManager.Users
            .FirstOrDefaultAsync(u => u.Id == vm.AssignedToId);
            //Validations for History
            if (ticket.DepartmentId != vm.DepartmentId)
            {
                _db.TicketHistories.Add(new TicketHistory
                {
                    TicketId = ticket.Id,
                    PropertyChanged = "Department",
                    OldValue = ticket.Department?.Name,
                    NewValue = newDepartment.Name,
                    ChangedByUserId = userId,
                    ChangedAt = DateTime.Now
                });

                ticket.DepartmentId = vm.DepartmentId;
            }

            if (ticket.PriorityId != vm.PriorityId)
            {
                _db.TicketHistories.Add(new TicketHistory
                {
                    TicketId = ticket.Id,
                    PropertyChanged = "Priority",
                    OldValue = ticket.TicketPriority?.Name,
                    NewValue = newPriority.Name,
                    ChangedByUserId = userId,
                    ChangedAt = DateTime.Now
                });

                ticket.PriorityId = vm.PriorityId;
            }

            if (ticket.CategoryId != vm.CategoryId)
            {
                _db.TicketHistories.Add(new TicketHistory
                {
                    TicketId = ticket.Id,
                    PropertyChanged = "Category",
                    OldValue = ticket.TicketCategory?.Name,
                    NewValue = newCategory.Name,
                    ChangedByUserId = userId,
                    ChangedAt = DateTime.Now
                });

                ticket.CategoryId = vm.CategoryId;
            }

            if (ticket.AssignedToId != vm.AssignedToId)
            {
                _db.TicketHistories.Add(new TicketHistory
                {
                    TicketId = ticket.Id,
                    PropertyChanged = "Assigned User",
                    OldValue = ticket.AssignedTo?.FirstName+" "+ ticket.AssignedTo?.LastName,
                    NewValue = newAssignedUser.FirstName +" "+ newAssignedUser.LastName,
                    ChangedByUserId = userId,
                    ChangedAt = DateTime.Now
                });

                ticket.AssignedToId = vm.AssignedToId;
            }

            await _db.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Ticket Updated Successfully."
                });

                //return RedirectToAction("Index");
            

        }


        //Update Only Title & Description
        public async Task<IActionResult> UpdateTitleDescription(TicketDetailsVM vm)
        {


            var ticket = await _db.Tickets
            .FirstOrDefaultAsync(t => t.Id == vm.Id);

            if (ticket == null)
            {
                return new JsonResult(new { error = "Ticket not found" })
                {
                    StatusCode = StatusCodes.Status404NotFound
                };
            }

            //UPDATE 
            ticket.Title = vm.Title;
            ticket.Description = vm.Description;
            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Ticket Updated Successfully."
            });
        }


        /*********************************/
        /******** COMMENTS **************/
        /********************************/
        public class AddCommentVM
        {
            public int TicketId { get; set; }
            public string Text { get; set; }
        }

        [HttpPost]
        [Area("Admin")]
        public async Task<IActionResult> AddComment([FromBody] AddCommentVM model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _userManager.FindByIdAsync(userId);

            if (model == null || string.IsNullOrWhiteSpace(model.Text))
                return BadRequest("Model is null or empty text");

            var comment = new TicketComment
            {
                TicketId = model.TicketId,
                Comment = model.Text,
                UserId = userId, //anadir al usuario del comentario
                CreatedAt = DateTime.Now
            };

            _db.TicketComments.Add(comment);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                text = comment.Comment,
                createdAt = comment.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                createdBy = user.FirstName + " " + user.LastName
            });
        }

        #endregion
        /*****************************************
         * ENDS -> Edit Ticket Region*/



        //END
    }
}

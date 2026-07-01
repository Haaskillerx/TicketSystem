using System;
using System.Collections.Generic;
using System.Text;

namespace TicketSystem.Models.ViewModels
{
    public class RegisterVW
    {
        public string? Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }

        public string? Password { get; set; } // opcional en edit

        public int DepartmentId { get; set; }

       // public List<SelectListItem> Departments { get; set; }

    }
}

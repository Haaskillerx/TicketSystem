using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using TicketSystem.Models.Models;
using TicketSystem.Models.Tickets;

namespace TicketSystem.Models.ViewModels
{
    public class TicketDetailsVM
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        //TEXT
        public string Status { get; set; }
        //TEXT 
        public string Priority { get; set; }
        //TEXT
        public string Department { get; set; }
        //TEXT
        public string AssignedTo { get; set; }
        public string CreatedBy { get; set; }

        public string CreatedById { get; set; }
        

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public List<TicketComment> Comments { get; set; }
        public List<TicketAttachment> Attachments { get; set; }
        public List<TicketHistory> History { get; set; }




        //FOR UPDATE
        //Departments ID & LIST
        public int DepartmentId { get; set; }
        public List<SelectListItem> Departments { get; set; } = new();

        //Categories ID & LIST
        public int CategoryId { get; set; }
        public List<SelectListItem> Categories { get; set; } = new();

        //Users Assigned ID & LIST
        public string AssignedToId { get; set; }

        public List<SelectListItem> AssignedUsers { get; set;  } = new();

        //Priorities ID & LIST
        public int PriorityId { get; set; }
        public List<SelectListItem> Priorities { get; set; } = new();

    }
}

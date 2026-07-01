using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TicketSystem.Models.Identity;
using TicketSystem.Models.Tickets;

namespace TicketSystem.Models.ViewModels
{
    public class CreateTicketVM
    {
        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        [Required]
        public int StatusId { get; set; }

        [Required]
        public int PriorityId { get; set; }

        [Required(ErrorMessage = "Please select a department.")]
        public int DepartmentId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        // User Who Create the Ticket
        /*
        [ForeignKey("CreatedBy")]
        public string CreatedById { get; set; } = null!;
        public ApplicationUser CreatedBy { get; set; } = null!;
        */


        // User Assigned
        [ForeignKey("AssignedTo")]
        public string? AssignedToId { get; set; }
        public ApplicationUser? AssignedTo { get; set; }



        public List<SelectListItem> UserToAssigned { get; set; } = new();
        public List<SelectListItem> Statuses { get; set; } = new();
        public List<SelectListItem> Priorities { get; set; } = new();
        public List<SelectListItem> Departments { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TicketSystem.Models.Identity;
using TicketSystem.Models.Models;

namespace TicketSystem.Models.Tickets
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;

        //Open, In Progress, Closed, etc.
        [ForeignKey("TicketStatus")]
        public int StatusId { get; set; }
        public TicketStatus TicketStatus { get; set; } = null!;

        //Priority (Low, Medium, high, Urgent)
        [ForeignKey("TicketPriority")]
        public int PriorityId { get; set; }
        public TicketPriority TicketPriority { get; set; } = null!;

        //Department for the ticket
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department Department {  get; set; } = null!;


        // User Who Create the Ticket
        [ForeignKey("CreatedBy")]
        public string CreatedById { get; set; } = null!;
        public ApplicationUser CreatedBy { get; set; } = null!;


        // User Assigned
        [ForeignKey("AssignedTo")]
        public string? AssignedToId { get; set; }
        public ApplicationUser? AssignedTo { get; set; }



        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; } 

        public DateTime? ClosedAt { get; set; }



        [ForeignKey("TicketCategory")]
        public int CategoryId { get; set; }
        public TicketCategory TicketCategory { get; set; } = null!;



        //inverse navigation
        public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();

        public ICollection<TicketHistory> History { get; set; } = new List<TicketHistory>();
        public ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();

        //end
    }
}

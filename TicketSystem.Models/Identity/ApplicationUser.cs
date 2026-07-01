using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TicketSystem.Models.Models;
using TicketSystem.Models.Tickets;

namespace TicketSystem.Models.Identity
{
    //we have to extend the class from IdentityUser, Inherit everything from IdentityUser
    //Install Microsoft.Extensions.Identity.Stores
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "FirstName is Required")]
        public required string FirstName { get; set; } 

        public string? LastName { get; set; }

        //[Required(ErrorMessage = "Address is Required")]
        public  string? Address { get; set; }

        //[Required(ErrorMessage = "City is Required")]
        public  string? City { get; set; }

        //[Required(ErrorMessage = "Country is Required")]
        public  string? Country { get; set; }


        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; } = null!;

  


        //Validar si es activo o no
        public bool IsActive { get; set; } = true;
        // Navigations
        public ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();

        public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();

        public ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();

        public ICollection<TicketAttachment> UploadedAttachments { get; set; } = new List<TicketAttachment>();

        public ICollection<TicketHistory> HistoryChanges { get; set; } = new List<TicketHistory>();


        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; } 

        //END
    }
}
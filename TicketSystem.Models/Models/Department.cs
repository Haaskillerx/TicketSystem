using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TicketSystem.Models.Identity;
using TicketSystem.Models.Tickets;

namespace TicketSystem.Models.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string ShortName { get; set; } = null!;

        public string? Description { get; set; } 

        //Navigation
        // Department has N Users
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();

        //Navigation
        // Department has many Tickets
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<TicketCategory> TicketCategories { get; set; } = new List<TicketCategory>();

        //end

    }
}

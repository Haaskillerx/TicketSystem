using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TicketSystem.Models.Tickets
{
    public class TicketPriority
    {
        [Key]
        public int Id { get; set; }

        //Low, Medium, High, Urgent
        [Required]
        public string Name { get; set; } = null!;

        //Inverse Navigation
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    }
}

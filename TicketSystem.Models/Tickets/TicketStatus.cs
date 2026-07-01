using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TicketSystem.Models.Tickets
{
    public  class TicketStatus
    {
        [Key]
        public int Id { get; set; }

        //1 Open , 2 In Progress, Pending, Resolved, 3 Closed, Canceled/Rejected
        [Required]
        public string Name { get; set; } = null!;

        //Inverse Navigation 
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    }
}

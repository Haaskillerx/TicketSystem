using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TicketSystem.Models.Identity;

namespace TicketSystem.Models.Tickets
{
    public class TicketHistory
    {
        [Key]
        public int Id { get; set; }

        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;

        public string PropertyChanged { get; set; } = null!;
        public string? OldValue { get; set; } = null!;
        public string NewValue { get; set; } = null!;

        [ForeignKey("ChangedBy")]
        public string? ChangedByUserId { get; set; } = null!;
        public ApplicationUser ChangedBy { get; set; } = null!;


        public DateTime ChangedAt { get; set; } = DateTime.Now;



    }
}

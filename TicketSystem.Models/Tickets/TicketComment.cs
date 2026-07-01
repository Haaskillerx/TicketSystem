using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TicketSystem.Models.Identity;

namespace TicketSystem.Models.Tickets
{
    public class TicketComment
    {
        [Key]
        public int Id { get; set; }


        [ForeignKey("Ticket")]
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;

        //Navigation

        [ForeignKey("User")]
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        [Required]
        public string Comment { get; set; } = null!;

        public DateTime CreatedAt {get;set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }


    }
}

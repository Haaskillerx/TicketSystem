using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TicketSystem.Models.Identity;

namespace TicketSystem.Models.Tickets
{
    public class TicketAttachment
    {
        [Key]
        public int Id { get; set; }


        //Foreign Key to the Ticket
        [ForeignKey("Ticket")]
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;


        //File Name and Path
        //Original File Name
        public string OriginalFileName { get; set; } = null!;

        public string StoredFileName { get; set; } = null!;

        public string FilePath { get; set; } = null!;

        public string Extension { get; set; } = null!;

        public long FileSize { get; set; }

        public string ContentType { get; set; } = null!;


        //public string FileName { get; set; } = null!;
        //public string FilePathURL { get; set; } = null!;

        [ForeignKey("UploadedBy")]
        public string UploadedByUserId { get; set; } = null!;
        public ApplicationUser UploadedBy { get; set; } = null!;

        public DateTime UploadedAt { get; set; } = DateTime.Now;



    }
}

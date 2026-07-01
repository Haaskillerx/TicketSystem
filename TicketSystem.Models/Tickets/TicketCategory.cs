using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TicketSystem.Models.Models;

namespace TicketSystem.Models.Tickets
{
    public class TicketCategory
    {
        [Key]
        public int Id { get; set; }


        /* IT	Hardware, Software, Network, Access
        Maintenance	Machine Failure, Preventive Maintenance, Calibration
        Quality	Defect, Non-Conformance, Customer Complaint
        HR	Vacation, Training, Benefits
        Safety	Incident, Near Miss, Unsafe Condition
        */
        [Required]
        public string Name { get; set; } = null!;



        //FK
        //[Required]
        //[ForeignKey("Department")]
        public int? DepartmentId { get; set; } 
        // Navigation
        public Department Department { get; set; } = null!;


        //Inverse Navigation
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();


        //end
    }
}

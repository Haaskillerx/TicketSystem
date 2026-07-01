using System;
using System.Collections.Generic;
using System.Text;

namespace TicketSystem.Models.ViewModels.TicketViewModels
{
    public class UpdateTicketVM
    {
        public int Id { get; set; }

        public int DepartmentId { get; set; }

        public int CategoryId { get; set; }

        public int PriorityId { get; set; }

        public string AssignedToId { get; set; }


        //DatosDelModal
        public string Title { get; set; }
        public string Description { get; set; }

    }
}

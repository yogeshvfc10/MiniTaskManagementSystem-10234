using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Application.DTO.Tasks
{
    public class TaskDto
    {
        //public int Id { get; set; }
        public string TicketNo { get; set; } = default!;
        public string WorkType { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Status { get; set; } = default!;
        public string Assigne { get; set; } = default!;
    }
}

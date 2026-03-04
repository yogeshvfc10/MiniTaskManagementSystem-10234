using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Domain.Models.Core
{
    public class SummaryBoardTaskDto
    {

        public string TicketNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string WorkType { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public AssignedUserDto AssignedUser { get; set; } = new();

    }
}

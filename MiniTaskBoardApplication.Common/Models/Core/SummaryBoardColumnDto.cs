using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Domain.Models.Core
{
    public class SummaryBoardColumnDto
    {
        public string Status { get; set; } = string.Empty;

        public int Count { get; set; }

        public List<SummaryBoardTaskDto> Tasks { get; set; } = new();
    }
}

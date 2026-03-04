using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Domain.Models.Core
{
    public class SummaryBoardDto
    {
        public List<SummaryBoardColumnDto> Columns { get; set; } = new();

    }
}

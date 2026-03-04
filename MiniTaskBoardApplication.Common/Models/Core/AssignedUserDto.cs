using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Domain.Models.Core
{
    public class AssignedUserDto
    {
        public string Name { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
    }
}

using MediatR;
using MiniTaskBoardApplication.Application.DTO.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Application.Core.Tasks.Command
{
    public class CreateTaskCommand : IRequest<int>
    {
        public TaskCreateDto Task { get; set; } = default!;  // ✅ PROPERTY
    }
}




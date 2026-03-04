using MediatR;
using MiniTaskBoardApplication.Domain.Models.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Application.Core.Tasks.Query
{
    public class GetSummaryBoardQuery : IRequest<SummaryBoardDto>
    {
    }
}

using MediatR;
using MiniTaskBoardApplication.Application.Core.Tasks.Query;
using MiniTaskBoardApplication.Domain.IRespository.Tasks;
using MiniTaskBoardApplication.Domain.Models.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTaskBoardApplication.Application.Core.Tasks.QueryHandlers
{
    public class GetSummaryBoardHandler : IRequestHandler<GetSummaryBoardQuery, SummaryBoardDto>
    {
        private readonly ITaskRepository _Repository;

        public GetSummaryBoardHandler(ITaskRepository boardRepository)
        {
            _Repository = boardRepository;
        }

        public async Task<SummaryBoardDto> Handle( GetSummaryBoardQuery request,  CancellationToken cancellationToken)
        {
            return await _Repository.GetSummaryBoardAsync();
        }
    }
}

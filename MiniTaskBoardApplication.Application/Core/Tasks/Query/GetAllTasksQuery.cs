using MediatR;
using MiniTaskBoardApplication.Application.DTO.Tasks;

namespace MiniTaskBoardApplication.Application.Core.Tasks.Query
{
    public class GetAllTasksQuery : IRequest<List<TaskDto>>
    {
    }
}

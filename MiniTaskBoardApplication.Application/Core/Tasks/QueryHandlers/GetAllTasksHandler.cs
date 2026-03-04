using MediatR;
using MiniTaskBoardApplication.Application.Core.Tasks.Query;
using MiniTaskBoardApplication.Application.DTO.Tasks;
using MiniTaskBoardApplication.Domain.IRespository.Tasks;

namespace MiniTaskBoardApplication.Application.Core.Tasks.QueryHandlers
{
    public class GetAllTasksHandler : IRequestHandler<GetAllTasksQuery, List<TaskDto>>
    {
        private readonly ITaskRepository _taskRepository;

        public GetAllTasksHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {
            var tasks = await _taskRepository.GetAllTaskAsync();

            return tasks.Select(t => new TaskDto
            {
                TicketNo = t.TicketNo,
                WorkType = t.WorkType,
                Description = t.Description,
                Status = t.Status,
                Assigne = t.AssignedUser.Username
            }).ToList();
        }
    }
}
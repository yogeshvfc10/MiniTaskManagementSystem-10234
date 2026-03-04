using MediatR;
using MiniTaskBoardApplication.Application.Core.Tasks.Query;
using MiniTaskBoardApplication.Application.DTO.Tasks;
using MiniTaskBoardApplication.Domain.IRespository.Tasks;

namespace MiniTaskBoardApplication.Application.Core.Tasks.QueryHandlers
{
    public class GetTaskByIdHandler : IRequestHandler<GetTaskByIdQuery, TaskDto?>
    {
        private readonly ITaskRepository _taskRepository;

        public GetTaskByIdHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskDto?> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetTaskByIdAsync(request.Id);

            if (task == null)
            {
                return null;
            }

            return new TaskDto
            {
                TicketNo = task.TicketNo,
                WorkType = task.WorkType,
                Description = task.Description,
                Status = task.Status,
                Assigne = task.AssignedUser.Username
            };
        }
    }
}

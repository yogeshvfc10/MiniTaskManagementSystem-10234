using MediatR;
using MiniTaskBoardApplication.Application.Core.Tasks.Command;
using MiniTaskBoardApplication.Domain.IRespository.Tasks;
using MiniTaskBoardApplication.Domain.Models.Core;

namespace MiniTaskBoardApplication.Application.Core.Tasks.CommandHandlers
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, int>
    {
        private readonly ITaskRepository _taskRepository;

        public CreateTaskCommandHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<int> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {

            var dto = request.Task;

            var task = new TaskItem
            {
                TicketNo = dto.TicketNo,
                WorkType = dto.WorkType,
                Description = dto.Description,
                AssignedUserId = dto.Assigne,
                Status = dto.Status
            };

            await _taskRepository.AddTaskAsync(task);

            return task.Id;
        }
    }
}


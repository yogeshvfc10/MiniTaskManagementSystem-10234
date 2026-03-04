using MediatR;
using MiniTaskBoardApplication.Application.Core.Tasks.Command;
using MiniTaskBoardApplication.Domain.IRespository.Tasks;

namespace MiniTaskBoardApplication.Application.Core.Tasks.CommandHandlers
{
    public class UpdateTaskHandler : IRequestHandler<UpdateTaskCommand, bool>
    {
        private readonly ITaskRepository _taskRepository;

        public UpdateTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<bool> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Task;

            var task = await _taskRepository.GetTaskByIdAsync(request.Id);

            if (task == null)
            {
                return false;
            }

            task.TicketNo = dto.TicketNo;
            task.WorkType = dto.WorkType;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.AssignedUserId = dto.Assigne;

            await _taskRepository.UpdateTaskAsync(task);

            return true;
        }
    }
}


using MediatR;
using MiniTaskBoardApplication.Application.DTO.Tasks;

namespace MiniTaskBoardApplication.Application.Core.Tasks.Command
{
    public class UpdateTaskCommand : IRequest<bool>
    {
        public int Id { get; set; }          

        public TaskCreateDto Task;

    }
}



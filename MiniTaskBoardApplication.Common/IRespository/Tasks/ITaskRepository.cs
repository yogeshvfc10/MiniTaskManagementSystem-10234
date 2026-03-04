using MiniTaskBoardApplication.Domain.Models.Core;

namespace MiniTaskBoardApplication.Domain.IRespository.Tasks
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllTaskAsync();

        Task<TaskItem?> GetTaskByIdAsync(int id);

        Task AddTaskAsync(TaskItem task);

        Task UpdateTaskAsync(TaskItem task);

        Task<SummaryBoardDto> GetSummaryBoardAsync();
    }
}

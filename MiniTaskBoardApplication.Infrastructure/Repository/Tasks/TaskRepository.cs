using Microsoft.EntityFrameworkCore;
using MiniTaskBoardApplication.Domain.IRespository.Tasks;
using MiniTaskBoardApplication.Domain.Models.Core;
using MiniTaskBoardApplication.Infrastructure.DbConnection;

namespace MiniTaskBoardApplication.Infrastructure.Repository.Tasks
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTaskAsync()
        {
            return await _context.Tasks
                .Include(t => t.AssignedUser)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _context.Tasks
                .Include(t => t.AssignedUser)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<SummaryBoardDto> GetSummaryBoardAsync()
        {
            var tasks = await _context.Tasks
                                      .Include(t => t.AssignedUser)
                                      .ToListAsync();

            var board = new SummaryBoardDto
            {
                Columns = tasks
                    .GroupBy(t => t.Status)
                    .Select(group => new SummaryBoardColumnDto
                    {
                        Status = group.Key,
                        Count = group.Count(),
                        Tasks = group.Select(t => new SummaryBoardTaskDto
                        {
                            TicketNo = t.TicketNo,
                            Description = t.Description,
                            WorkType = t.WorkType,
                            Tags = new List<string> { t.WorkType }, // Example tag

                            AssignedUser = new AssignedUserDto
                            {
                                Name = t.AssignedUser.Username,
                                Initials = GetInitials(t.AssignedUser.Username)
                            }

                        }).ToList()

                    }).ToList()
            };

            return board;
        }

        // ---------------------------
        // Helper Method
        // ---------------------------
        private string GetInitials(string name)
        {
            return string.Join("",
                name.Split(' ')
                    .Select(x => x[0])
                    .ToArray());
        }

        public async Task AddTaskAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }
    }
}
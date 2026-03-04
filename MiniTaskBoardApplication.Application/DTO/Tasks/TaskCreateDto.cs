

namespace MiniTaskBoardApplication.Application.DTO.Tasks
{
    public class TaskCreateDto
    {
        public string TicketNo { get; set; } = default!;
        public string WorkType { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Status { get; set; } = default!;
        public int Assigne { get; set; } = default!;
    }
}
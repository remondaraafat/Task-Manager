namespace Task.Dtos
{
    public class TaskItemCreateDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; } = false;

    }
}

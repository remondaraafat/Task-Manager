using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task.Models
{
    public class TaskItem: BaseEntity
    {
       
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(150, ErrorMessage = "Title can't exceed 150 characters")]
        public string Title { get; set; }

        public bool IsCompleted { get; set; }=false;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }//=DateTime.UtcNow;
    }
}

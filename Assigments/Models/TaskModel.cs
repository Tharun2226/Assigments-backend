namespace Assigments.Models
{
    public class TaskModel
    {
        public int TaskId { get; set; }         // Matches TaskId in DB
        public string Title { get; set; }       // Matches Title in DB
        public string Description { get; set; } // Matches Description in DB
        public bool IsCompleted { get; set; }   // Matches IsCompleted in DB
        public DateTime CreatedDate { get; set; } // Matches CreatedDate in DB
        public DateTime? DueDate { get; set; }  // Matches DueDate in DB (nullable)
    }
}

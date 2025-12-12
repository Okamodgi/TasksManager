namespace TasksManager
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CreatedAt { get; set; }
        public string DueDate { get; set; }
        public string Status { get; set; }
        public int Priority { get; set; }
    }
}

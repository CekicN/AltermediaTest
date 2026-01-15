namespace AltermediaZadatak.Models
{
    public class Newspaper
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }

        public string CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; }

        public string? NewspaperLockId { get; set; }
        public NewspaperLock? NewspaperLock {get; set;}
    }
}

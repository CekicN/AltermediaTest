namespace AltermediaZadatak.Models
{
    public class NewspaperLock
    {
        public string Id { get; set; }
        public DateTime Expired { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }

        public string NewspaperId { get; set; }
        public Newspaper NewsPaper { get; set; }
    }
}

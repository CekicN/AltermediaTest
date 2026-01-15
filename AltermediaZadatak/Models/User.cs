using System.ComponentModel.DataAnnotations;

namespace AltermediaZadatak.Models
{
    public class User
    {
        public string Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public List<Newspaper> Newspapers {get;set;}

        public string? NewspaperLockId { get; set; }
        public NewspaperLock? NewspaperLock { get; set; }
    }
}

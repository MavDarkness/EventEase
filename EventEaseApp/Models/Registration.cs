using System.ComponentModel.DataAnnotations;

namespace EventEaseApp
{
    public class Registration
    {
        public int EventId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public Registration()
        {
            EventId = 0;
            FullName = string.Empty;
            Email = string.Empty;
        }
        public Registration(int id)
        {
            EventId = id;
            FullName = string.Empty;
            Email = string.Empty;
        }

        public Registration(int id, string fullName, string email)
        {
            EventId = id;
            FullName = fullName;
            Email = email;
        }
    }
}
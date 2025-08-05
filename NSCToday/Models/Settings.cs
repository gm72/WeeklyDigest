using System.ComponentModel.DataAnnotations;

namespace NSCToday.Models
{
    
    public class Settings
    {
        [Key]
        public int ID { get; set; }

        public string UserId { get; set; }

        public string Username { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string Email { get; set; }
        
        public bool Subscription { get; set; }

        public enum ListFrequency
        {
            Daily,
            Weekly
        }

        public ListFrequency Frequency { get; set; }
        
        public enum DayOfWeek
        {
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }

        public DayOfWeek WeekDays { get; set; }
        
        public int AccessLevel { get; set; }

    }
}

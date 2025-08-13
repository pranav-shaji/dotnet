using System.ComponentModel.DataAnnotations;

namespace webapi
{
    public class User
    {
        public int Id { get; set; } // Primary Key
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

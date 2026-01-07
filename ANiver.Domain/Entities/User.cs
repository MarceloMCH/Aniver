using System;
using System.Collections.Generic;
using System.Text;

namespace Aniver.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string? Cpf  { get; set; }
        public bool Notification { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Password { get; set; }
        public DateTime BirthData { get; set; }

        public ICollection<Hobbies> Hobbies { get; set; } = new List<Hobbies>();
    }
}

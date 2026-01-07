using System;
using System.Collections.Generic;
using System.Text;

namespace Aniver.Domain.Entities
{
    public class Hobbies
    {
        public int HobbiesId { get; set; }
        public string? Label { get; set; }

        public User? User { get; set; }
    }
}

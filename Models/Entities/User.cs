using System;
using System.Collections.Generic;
using System.Text;

namespace grocery_app.Models.Entities
{
    public class User
    {
        public string? Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Username { get; set; }
    }
}

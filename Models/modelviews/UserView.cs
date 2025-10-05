using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebRestful_nfw.Models.modelviews
{
    public class UserView
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool Role { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }

    }
}
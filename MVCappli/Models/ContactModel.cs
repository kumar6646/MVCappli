using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCappli.Models
{
    public class ContactModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public bool Subscribe { get; set; }
        // Additional properties can be added as needed
    }
}
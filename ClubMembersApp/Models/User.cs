using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace ClubShoghZendegi.Models
{
    public class User
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        public string FirstName { get; set; }
        
        public string LastName { get; set; }
        
        public string FatherName { get; set; }
        
        public DateTime BirthDay { get; set; }
        
        public string Email { get; set; }
        
        public string Codepost { get; set; }
        public string PhoneNumber { get; set; }
        
        public string Password { get; set; }
        
        public string AddresFirst { get; set; }
        
        
        
    }
}


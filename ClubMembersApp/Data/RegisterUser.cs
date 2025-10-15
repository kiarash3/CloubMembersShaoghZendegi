using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClubShoghZendegi.Models;
using ClubShoghZendegi.FildVallid; //کد vallidation

namespace ClubMembersApp.Data
{
    public class RegisterUser : IRegister
    {
        public bool PhoneExists(string phone)
        {
            bool PhoneExists = false;
            using (var dbContext = new ClubMembersContext())
            {
                PhoneExists = dbContext.Users.Any(p => p.PhoneNumber == phone);
            }
            return PhoneExists;
            
        }
        
        public bool EmailExists(string Email)
        {
            bool EmailExists = false;
            using (var dbContext = new ClubMembersContext())
            {
                EmailExists = dbContext.Users.Any(p => p.PhoneNumber == Email);
            }
            return EmailExists;
            
        }
        
        public bool Register(string[] fields)
        {
            using (var dbContexe = new ClubMembersContext())
            {
                User user = new User
                {
                    FirstName = fields[(int)FildConstac.UserRegistrationField.FirstName],
                    LastName = fields[(int)FildConstac.UserRegistrationField.LastName],
                    PhoneNumber = fields[(int)FildConstac.UserRegistrationField.Phone],
                    Password = fields[(int)FildConstac.UserRegistrationField.Password],
                    BirthDay = DateTime.Parse(fields[(int)FildConstac.UserRegistrationField.BirthDay]),
                    Email = fields[(int)FildConstac.UserRegistrationField.Email],
                    Codepost = fields[(int)FildConstac.UserRegistrationField.Codepost],
                    FatherName = fields[(int)FildConstac.UserRegistrationField.FatherName],
                    AddresFirst = fields[(int)FildConstac.UserRegistrationField.AddressFirstLine] + " "+ // اینجا دوتا شرط آدرس گأاشتیم یه جا
                      fields[(int)FildConstac.UserRegistrationField.AddressLastLine]
                };
                dbContexe.Users.Add(user);
                dbContexe.SaveChanges();
            }return true;
        }
    }
    
}


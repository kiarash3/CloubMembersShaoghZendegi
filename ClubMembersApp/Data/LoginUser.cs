using System;
using System.Collections.Generic;
using System.Data;
using ClubShoghZendegi.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ClubMembersApp.Data
{
    public class LoginUser : Ilogin
    {
        public User Login(string phone, string password)
        {
            // for saved in db
            User user = null;
            using (var dbContext = new ClubMembersContext())
            {
                //برای اینکه اگه کاربر ثبت  شده باشئ
                user = dbContext.Users.FirstOrDefault(u => u.PhoneNumber.Equals(phone) && u.Password.Equals(password));
            }
            return user;
        }
    }
    
}


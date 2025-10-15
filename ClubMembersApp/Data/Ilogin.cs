using ClubMembersApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using ClubShoghZendegi.Models;


namespace ClubMembersApp.Data
{
    public interface Ilogin
    {
        User Login(string phone, string password);
    }
    
}


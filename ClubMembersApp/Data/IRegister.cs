using System;
using System.Collections.Generic;
using System.Data;


namespace ClubMembersApp.Data
{
    public interface IRegister
    {
        bool Register(string[] fields);
        
        bool PhoneExists (string phone);
        
        bool EmailExists (string email);
        
    }
    
}


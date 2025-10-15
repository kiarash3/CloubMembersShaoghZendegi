using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClubShoghZendegi.FildVallid;
using ClubShoghZendegi.Models;


namespace ClubShoghZendegi.View
{
    public class WelcomeUserView: IView
    {
        
        User _user = null;

        public WelcomeUserView(User user)
        {
            _user = user;
        }

        public IFildValidate FildValidate => null;

        public void RunView()
        {
            
            Console.Clear();
            CommonOutputText.WriteLineMainHeading();
            
            CommonOutputFormat.ChangeNamecColor(FontThem.Succec);
            Console.WriteLine($"Hi {_user.FirstName} !! {Environment.NewLine} Welcom to ClubShoghZendegi");
            CommonOutputFormat.ChangeNamecColor(FontThem.Deafult);
            Console.ReadKey();
            
        }

    }
    
}


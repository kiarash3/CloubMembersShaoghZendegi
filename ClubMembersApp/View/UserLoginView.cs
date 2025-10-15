using System;
using System.Collections.Generic;
using System.Text;
using ClubMembersApp.Data;
using ClubShoghZendegi.FildVallid;
using ClubShoghZendegi.Models;

// برای نمای ورود کاربر
namespace ClubShoghZendegi.View
{
    public class UserLoginView:IView
    {
        Ilogin _login = null;
        
        public IFildValidate FildValidate => null;

        public UserLoginView(Ilogin login)
        {
            _login = login;
        }
        public void RunView()
        {
            CommonOutputText.WriteLineMainHeading();
            
            CommonOutputText.WriteLineLoginHeading();
            
            Console.WriteLine("Enter your phone number:");
            string phoneNumber = Console.ReadLine();
            
            Console.WriteLine("Enter your Password:");
            string password = Console.ReadLine();
            
            //Console.WriteLine("Enter your phone number:");
            //string passwordcorrent = Console.ReadLine();
            
            User user = _login.Login(phoneNumber, password);

            if (user != null)
            {
                WelcomeUserView welcomeUserView = new WelcomeUserView(user);
                welcomeUserView.RunView();
            }
            else
            {
                Console.Clear();
                CommonOutputFormat.ChangeNamecColor(FontThem.Danger);
                Console.WriteLine("Invalid data");
                CommonOutputFormat.ChangeNamecColor(FontThem.Deafult);
                Console.ReadKey();
            }
            
        }

        
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClubShoghZendegi.FildVallid;


namespace ClubShoghZendegi.View
{
    public class Mainview : IView
    {
        public IFildValidate FildValidate => null;

        IView _registerview = null;
        IView _loginview = null;
        
        public Mainview(IView registerview, IView loginview)
        {
            _registerview =  registerview;
            _loginview = loginview;
        }
        public void RunView()
        {
            
             
            CommonOutputText.WriteLineMainHeading();

            Console.WriteLine("please press 'L' to Login or if you are not  Register press 'R' registered");
            
            ConsoleKey key = Console.ReadKey().Key;

            if (key == ConsoleKey.L)
            {
                RunUserRegisterationView();
                RunLoginView();
            }
            else if (key == ConsoleKey.R)
            {
                RunLoginView();
            }
            else
            {
                Console.Clear();
                Console.WriteLine();
                Console.ReadKey();
            }
        }

        private void  RunUserRegisterationView()
        {
            _registerview.RunView();
        }

        private void RunLoginView()
        {
            _loginview.RunView();
        }
    }
}
    


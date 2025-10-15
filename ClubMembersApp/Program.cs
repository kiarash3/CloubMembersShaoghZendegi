using System;
using ClubMembersApp;
using ClubShoghZendegi.View;

namespace ClubShoghZendegi
{
    public class Program
    {
        static void Main(string[] args)
        {
            IView mainview = Factory.GetMainViewObject();
            mainview.RunView();
            
            Console.ReadKey();

        }
        
    }
}


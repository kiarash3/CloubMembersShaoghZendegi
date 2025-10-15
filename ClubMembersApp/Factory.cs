using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClubShoghZendegi.View;
using  ClubMembersApp.Data;
using ClubShoghZendegi.FildVallid;

namespace ClubShoghZendegi
{
    public static class Factory
    {
        public static IView GetMainViewObject()
        {
            Ilogin login = new LoginUser();
            IRegister  register = new RegisterUser();
            IFildValidate userRegisterValidator = new UserRegisterValidator(register);
            userRegisterValidator.InitializeValidatorDelegates();

            IView registerview = new UserRegisterationView(userRegisterValidator,register);
            IView loginview = new UserLoginView(login);
            IView Mainview = new Mainview(loginview, registerview);
            
            return Mainview;
        }
    }
    
}


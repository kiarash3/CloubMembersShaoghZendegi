using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClubShoghZendegi.FildVallid;

namespace ClubShoghZendegi.View
{
    public interface IView
    {
        void RunView();
        
        IFildValidate FildValidate{ get; } 
    
    }
    
}


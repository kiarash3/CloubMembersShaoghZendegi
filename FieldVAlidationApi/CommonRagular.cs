using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonRagular
{
    public class CommonRagularValid
    {
        public const string Phonenumber = @"^(?:(?:(?:\\+?|00)(98))|(0))?((?:90|91|92|93|99)[0-9]{8})$";

        public const string Codepost = @"\b(?!(\d)\1{3})[13-9]{4}[1346-9][013-9]{5}\b";

        public const string Password = @"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[a-zA-Z]).{8,}$";

        public const string Email = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
    }
}


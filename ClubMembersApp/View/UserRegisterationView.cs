using System;
using ClubMembersApp.Data;
using ClubShoghZendegi.FildVallid;

namespace ClubShoghZendegi.View
{
    public class UserRegisterationView : IView
    {
        private IFildValidate _fildValidate = null;
        private IRegister _register = null;

        public IFildValidate FildValidate => _fildValidate;

        public UserRegisterationView(IFildValidate fildValidate, IRegister register)
        {
            _fildValidate = fildValidate;
            _register = register;
        }

        public void RunView()  // for getting input from user and 1 capital letter, 1 digit, 1 special character and the length should be between 6-10 characters"
        {
            CommonOutputText.WriteLineMainHeading();
            CommonOutputText.WriteLineRegisteratiaHeading();
            // passwoed : Your password must contain at least 1 small-case letter and 
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.Phone] = GetInputFormUser(FildConstac.UserRegistrationField.Phone,"please enter your phone number: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.FirstName] = GetInputFormUser(FildConstac.UserRegistrationField.FirstName,"please enter your FirstName: ");
            //_fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.FirstName] = GetInputFormUser(FildConstac.UserRegistrationField.FirstName,"please enter your FirstName: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.LastName] = GetInputFormUser(FildConstac.UserRegistrationField.LastName,"please enter your LastName: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.Email] = GetInputFormUser(FildConstac.UserRegistrationField.Email,"please enter your Email: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.FatherName] = GetInputFormUser(FildConstac.UserRegistrationField.FatherName,"please enter your FatherName: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.Password] = GetInputFormUser(FildConstac.UserRegistrationField.Password,$"please enter your Password.{Environment.NewLine} Your password must contain at least 1 small-case letter {Environment.NewLine}1 capital letter, 1 digit, 1 special character{Environment.NewLine} and the length should be between 6-10 characters: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.Passwordcompare] = GetInputFormUser(FildConstac.UserRegistrationField.Passwordcompare,"please enter your password again number: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.Codepost] = GetInputFormUser(FildConstac.UserRegistrationField.Codepost,"please enter your codepost: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.BirthDay] = GetInputFormUser(FildConstac.UserRegistrationField.BirthDay,"please enter your BirthDay: ");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.AddressFirstLine] = GetInputFormUser(FildConstac.UserRegistrationField.AddressFirstLine,"please enter your AddressFirstLine:");
            _fildValidate.FieldArray[(int)FildConstac.UserRegistrationField.AddressLastLine] = GetInputFormUser(FildConstac.UserRegistrationField.AddressLastLine,"please enter your AddressLastLine:");
            RegisterUser();
        }
        
        //ثبت اطلاعات در db
        private void RegisterUser()
        {
            _register.Register(_fildValidate.FieldArray);
            CommonOutputFormat.ChangeNamecColor(FontThem.Succec);
            Console.WriteLine("You have successfully registered. please  any key to login");
            CommonOutputFormat.ChangeNamecColor(FontThem.Deafult);
            Console.ReadKey();
        }

        // گرفتن ورودی معتبر از کاربر
        private string GetInputFormUser(FildConstac.UserRegistrationField field, string prompttext)
        {
            string fieldvalt = "";

            do
            {
                Console.Write(prompttext);
                fieldvalt = Console.ReadLine();
            }
            while (!ValidateField(field, fieldvalt));

            return fieldvalt;
        }

        // بررسی اعتبار مقدار واردشده
        private bool ValidateField(FildConstac.UserRegistrationField field, string fieldvalue)
        {
            
            if (!_fildValidate.ValidatorDel((int) field, fieldvalue, _fildValidate.FieldArray,out string fieldInvalidMessage)) // یعنی فیلد نامعتبر است
            {
                CommonOutputFormat.ChangeNamecColor(FontThem.Danger);
                Console.WriteLine(fieldInvalidMessage);
                CommonOutputFormat.ChangeNamecColor(FontThem.Deafult);
                return false;
            }

            return true; // فیلد معتبر است
        }


    }
}
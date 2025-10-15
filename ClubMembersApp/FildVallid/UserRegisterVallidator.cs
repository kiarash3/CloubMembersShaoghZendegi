using System;
using ClubMembersApp.Data;
using System.Collections.Generic;
using System.Text;

namespace ClubShoghZendegi.FildVallid
{

    public class UserRegisterValidator : IFildValidate
    {
        // add private for debug
        private const int Firstname_Min_Length = 2;
        private const int Firstname_Max_Length = 100;
        private const int Lastname_Min_Length = 2;
        private const int Lastname_Max_Length = 100;
        private const int Father_name_Min = 2;
        private const int Father_name_Max= 100;
        private const int Code_post_fix = 10;


        delegate bool PhoneExsitsDel(string phone);
        delegate bool EmailExsitsDel(string email);
        
        
        private IFildValidate.FieldValidatorDel _fieldValidatorDel = null;
        private RequiredValidDel _requiredValidDel = CommonFieldValidatorFunction.RequiredFieldValidator;
        private StringLengthValidDel _stringLengthValidDel = CommonFieldValidatorFunction.StringLengthValidator;
        private StringFixcodeDel _stringFixcodeDel = CommonFieldValidatorFunction.StringFixcodeValidator;
        private PatternMatchDel _patternMatchDel = CommonFieldValidatorFunction.PatternMatchValidator;
        private ComparisonValidDel _comparisonValidDel = CommonFieldValidatorFunction.ComparisonValidator;

        
        private PhoneExsitsDel _phoneExsitsDel = null;
        private EmailExsitsDel _emailExistsDel = null;
        
        IRegister _register = null;
        string[] _fieldArray = null;

        public string[] FieldArray
        {
            get
            {
                if (_fieldArray == null)
                    _fieldArray = new string[Enum.GetValues(typeof(FildConstac.UserRegistrationField)).Length];
                return _fieldArray;
            }
        }

        public IFildValidate.FieldValidatorDel ValidatorDel => _fieldValidatorDel;
        
       // کاربر قبلا ثبت نام کرده است یا 
       public UserRegisterValidator(IRegister register)
       {
           _register = register;
       }

        public void InitializeValidatorDelegates()
        {

            _fieldValidatorDel = new IFildValidate.FieldValidatorDel(ValidateField);
            _phoneExsitsDel = new PhoneExsitsDel(_register.PhoneExists);//برای برسی کاربر تکراری
            _emailExistsDel = new EmailExsitsDel(_register.EmailExists);
            _requiredValidDel = CommonFieldValidatorFunction.RequiredFieldValidator;
            _stringLengthValidDel = CommonFieldValidatorFunction.StringLengthValidator;
            _stringFixcodeDel = CommonFieldValidatorFunction.StringFixcodeValidator;
            _patternMatchDel = CommonFieldValidatorFunction.PatternMatchValidator;
            _comparisonValidDel = CommonFieldValidatorFunction.ComparisonValidator;
        }


        private bool ValidateField(int fieldIndex, string fieldValue, string[] FieldArray,
            out string fieldInvalidMessage)
        {
            fieldInvalidMessage = "";
            var userRegistrationField = (FildConstac.UserRegistrationField)fieldIndex;
            //این یخش برای اععتبارسنجی
            switch (userRegistrationField)
            {
                case FildConstac.UserRegistrationField.Phone:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue)) ? $"You must enter a value for field:{Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}" : "";
                    fieldInvalidMessage = (fieldInvalidMessage == "" && !_patternMatchDel(fieldValue,CommonRagular.CommonRagularValid.Phonenumber)) ? $"You must enter a valid phone address{Environment.NewLine}" : fieldInvalidMessage;
                    fieldInvalidMessage = (fieldInvalidMessage == "" && _phoneExsitsDel(fieldValue)) ? $"This email address already exists. Please try again{Environment.NewLine}" : fieldInvalidMessage;
                    break;

                case FildConstac.UserRegistrationField.FirstName:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue))
                        ? $"You must enter value for field: {Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}"
                        : "";
                    fieldInvalidMessage =
                        (fieldInvalidMessage == "" &&
                         !_stringLengthValidDel(fieldValue, Firstname_Max_Length, Firstname_Min_Length))
                            ? $"must we betwen {Firstname_Min_Length} and {Firstname_Max_Length}{Environment.NewLine}"
                            : "";
                    break;

                case FildConstac.UserRegistrationField.LastName:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue))
                        ? $"You must enter value for field: {Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}"
                        : "";
                    fieldInvalidMessage =
                        (fieldInvalidMessage == "" &&
                         !_stringLengthValidDel(fieldValue, Lastname_Max_Length, Lastname_Min_Length))
                            ? $"must we betwen {Lastname_Min_Length} and {Lastname_Max_Length}{Environment.NewLine}"
                            : "";
                    break;
                
                case FildConstac.UserRegistrationField.FatherName:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue))
                        ? $"You must enter value for field: {Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}"
                        : "";
                    fieldInvalidMessage =
                        (fieldInvalidMessage == "" &&
                         !_stringLengthValidDel(fieldValue, Father_name_Max, Father_name_Min))
                            ? $"must we betwen {Father_name_Min} and {Father_name_Max}{Environment.NewLine}"
                            : "";
                    break;
                

                case FildConstac.UserRegistrationField.Codepost:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue))
                        ? $"You must enter value for field: {Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}"
                        : "";
                    fieldInvalidMessage =
                        (fieldInvalidMessage == "" && !_stringFixcodeDel(fieldValue,
                            CommonRagular.CommonRagularValid.Codepost, Code_post_fix))
                            ? $"must cod post {Code_post_fix} and You must enter code number vilid field: {Environment.NewLine}"
                            : "";
                    break;
                
                case FildConstac.UserRegistrationField.Password:
                    if (!_requiredValidDel(fieldValue))
                    {
                        fieldInvalidMessage = $"You must enter value for field: {userRegistrationField}{Environment.NewLine}";
                    }
                    else if (!_patternMatchDel(fieldValue, CommonRagular.CommonRagularValid.Password))
                    {
                        fieldInvalidMessage = $"Password must contain at least 1 lowercase letter, 1 uppercase letter, 1 digit, 1 special character, and be 6–10 characters long.{Environment.NewLine}";
                    }
                    break;
                
                case FildConstac.UserRegistrationField.Email:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue)) ? $"You must enter a value for field:{Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}" : "";
                    fieldInvalidMessage = (fieldInvalidMessage == "" && !_patternMatchDel(fieldValue,CommonRagular.CommonRagularValid.Email)) ? $"You must enter a valid Email address{Environment.NewLine}" : fieldInvalidMessage;
                    fieldInvalidMessage = (fieldInvalidMessage == "" && _phoneExsitsDel(fieldValue)) ? $"This email address already exists. Please try again{Environment.NewLine}" : fieldInvalidMessage;
                    break;

                case FildConstac.UserRegistrationField.Passwordcompare:
                    if (!_requiredValidDel(fieldValue))
                    {
                        fieldInvalidMessage = $"You must re-enter your password.{Environment.NewLine}";
                    }
                    else
                    {
                        string originalPassword = FieldArray[(int)FildConstac.UserRegistrationField.Password];
                        if (string.IsNullOrEmpty(originalPassword))
                        {
                            fieldInvalidMessage = "Again password is missing for comparison.";
                        }
                        else if (!_comparisonValidDel(fieldValue, originalPassword))
                        {
                            fieldInvalidMessage = "Passwords do not match. Please try again.";
                        }
                    }
                    break;


                //Address
                case FildConstac.UserRegistrationField.AddressFirstLine:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue))
                        ? $"You must enter value for field: {Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}"
                        : "";
                    break;
                
                case FildConstac.UserRegistrationField.BirthDay:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue))
                        ? $"You must enter value for field: {Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}"
                        : "";
                    break;
                
                case FildConstac.UserRegistrationField.AddressLastLine:
                    fieldInvalidMessage = (!_requiredValidDel(fieldValue))
                        ? $"You must enter value for field: {Enum.GetName(typeof(FildConstac.UserRegistrationField), userRegistrationField)}{Environment.NewLine}"
                        : "";
                    break;
                default:
                    throw new ArgumentException("This field doesn't exist");
            }

            return (string.IsNullOrEmpty(fieldInvalidMessage));  // یعنی اگه مقادیر کاربر بدون اررو وارد شده باشد 
        }
    }
}

// برای رابط validator

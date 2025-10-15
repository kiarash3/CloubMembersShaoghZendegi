using System;
using System.Text.RegularExpressions;

namespace ClubShoghZendegi.FildVallid
{
    // 🎯 تعریف Delegate ها
    public delegate bool RequiredValidDel(string fieldValue);
    public delegate bool StringLengthValidDel(string fieldValue, int max, int min);
    public delegate bool StringFixcodeDel(string fieldValue,string pattern, int fixcode);
    public delegate bool PatternMatchDel(string fieldValue, string pattern);
    public delegate bool ComparisonValidDel(string fieldVal1, string fieldVal2);

    public class CommonFieldValidatorFunction
    {
        // 🔒 فیلدهای استاتیک برای ذخیره Delegateها
        
        private static RequiredValidDel _requiredValidDel;
        private static StringLengthValidDel _stringLengthValidDel;
        private static PatternMatchDel _patternMatchDel;
        private static StringFixcodeDel _stringfixcodeDel;
        private static ComparisonValidDel _comparisonValidDel;

        // ✅ پراپرتی‌ها برای دسترسی به Delegateها
        public static RequiredValidDel RequiredFieldValidator
        {
            get
            {
                return _requiredValidDel ??= new RequiredValidDel(RequiredFieldValidatorMethod);
            }
        }

        public static StringLengthValidDel StringLengthValidator
        {
            get
            {
                return _stringLengthValidDel ??= new StringLengthValidDel(StringLengthValidatorMethod);
            }
        }

        public static PatternMatchDel PatternMatchValidator
        {
            get
            {
                return _patternMatchDel ??= new PatternMatchDel(PatternMatchValidatorMethod);
            }
        }
        
        public static StringFixcodeDel StringFixcodeValidator
        {
            get
            {
                return _stringfixcodeDel ??= new StringFixcodeDel(StringFixcodeValidatorMethod);
            }
        }
        
        public static ComparisonValidDel ComparisonValidator
        {
            get
            {
                return _comparisonValidDel ??= new ComparisonValidDel(ComparisonValidatorMethod);
            }
        }
        
        

        // 🧠 متدهای واقعی برای اعتبارسنجی

        // چک می‌کند مقدار خالی نباشد
        private static bool RequiredFieldValidatorMethod(string fieldValue)
        {
            return !string.IsNullOrWhiteSpace(fieldValue);
        }

        // چک می‌کند طول رشته بین min و max باشد
        private static bool StringLengthValidatorMethod(string fieldValue, int max, int min)
        {
            return fieldValue != null && fieldValue.Length >= min && fieldValue.Length <= max;
        }

        // چک می‌کند رشته با الگوی regex مطابقت دارد یا نه
        private static bool PatternMatchValidatorMethod(string fieldValue, string pattern)
        {
            if (string.IsNullOrEmpty(fieldValue) || string.IsNullOrEmpty(pattern))
                return false;

            Regex regex = new Regex(pattern);
            return regex.IsMatch(fieldValue);
        }

        private static bool StringFixcodeValidatorMethod(string fieldValue, string pattern, int fixcode)
        {
            if (string.IsNullOrEmpty(fieldValue) || string.IsNullOrEmpty(pattern))
                return false;

            if (fixcode == fieldValue.Length)
            {
                Regex regex = new Regex(pattern);
                return regex.IsMatch(fieldValue);
            }
            return false;
        }

        // چک می‌کند دو مقدار با هم برابرند یا نه
        private static bool ComparisonValidatorMethod(string fieldVal1, string fieldVal2)
        {
            return string.Equals(fieldVal1, fieldVal2, StringComparison.Ordinal);
        }
    }
}

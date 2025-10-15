using System;
using System.Text;
using System.Collections.Generic;

namespace ClubShoghZendegi.FildVallid
{
    public interface IFildValidate
    {
        // Delegate تعریف تابع اعتبارسنجی
        public delegate bool FieldValidatorDel(int fieldIndex, string fieldValue, string[] fieldArray, out string fieldInvalidMessage);

        // متد برای مقداردهی اولیه‌ی delegateها
        void InitializeValidatorDelegates();

        // آرایه‌ای از فیلدها
        string[] FieldArray { get; }

        // پراپرتی برای گرفتن delegate
        FieldValidatorDel ValidatorDel { get; }
    }
}
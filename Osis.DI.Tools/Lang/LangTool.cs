using System;
using System.Text.RegularExpressions;

namespace Osis.DI.Tools.Lang
{
    public class LangTool
    {
        public enum CaseMode
        {
            Original,
            Upper,
            Lower
        }
        public static string Normalize(
            string value,
            CaseMode caseMode = CaseMode.Original, string seperator = null)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            if (value.Length == 0)
                throw new ArgumentException(
                    "Input value is empty.", "value");

            // 공백 제거
            string result = Regex.Replace(value, @"\s+", "");

            if (result.Length == 0)
                throw new ArgumentException(
                    "Input value contains only whitespace.", "value");

            //  입력된 구분자 있을 경우 제거
            if (!string.IsNullOrEmpty(seperator))
            {
                // string은 불변이므로 Replace 반환값을 저장한다.
                result = result.Replace(seperator, "");
            }

            if (result.Length == 0)
                throw new ArgumentException(
                    "Input value is empty after normalization.", "value");

            switch (caseMode)
            {
                case CaseMode.Upper:
                    return result.ToUpperInvariant();

                case CaseMode.Lower:
                    return result.ToLowerInvariant();

                case CaseMode.Original:
                    return result;

                default:
                    throw new ArgumentOutOfRangeException("caseMode");
            }            
        }
    }
}

using System;

namespace Osis.DI.Con.Common
{
    public class Parameter
    {
        public string Name { get; private set; }
        public bool Required { get; private set; }
        public string DefaultValue { get; private set; }

        // 실제 전달받은 값
        public string Value { get; private set; }

        public Parameter(
            string name,
            bool required = false,
            string defaultValue = null,
            string value = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "파라미터 이름이 필요합니다.", "name");

            Name = name;
            Required = required;
            DefaultValue = defaultValue;
            Value = value;
        }
    }
}

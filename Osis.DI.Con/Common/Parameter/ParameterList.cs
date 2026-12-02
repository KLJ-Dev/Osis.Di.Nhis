using System;
using System.Collections.Generic;

namespace Osis.DI.Con.Common
{
    /// <summary>
    /// 이름(대소문자 무시)으로 Parameter와 Value를 조회할 수 있는 목록.
    /// 중복 이름의 등록은 입력 파서에서 검증한다.
    /// </summary>
    public class ParameterList : List<Parameter>
    {
        public ParameterList() { }

        public ParameterList(IEnumerable<Parameter> parameters) : base(parameters) { }

        public Parameter Get(string name)
        {
            return Find(p => p != null &&
                string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public string GetValue(string name)
        {
            Parameter parameter = Get(name);
            return parameter == null ? null : parameter.Value;
        }

        public bool ContainsName(string name)
        {
            return Get(name) != null;
        }

        public string this[string name]
        {
            get { return GetValue(name); }
        }
    }
}


using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using Osis.DI.Con.Common;
using Osis.DI.Tools.Json;
using Osis.DI.Tools.Lang;

namespace Osis.DI.Exctr.Common
{
    public class CommandParser
    {
        /// <summary>
        /// 입력 문자열의 시작과 끝을 기준으로 XML 또는 JSON 형식을 판별한다.
        /// </summary>
        public static ParameterList Extract(
            string command,
            bool normalize = true)
        {
            if (string.IsNullOrWhiteSpace(command))
                throw new ArgumentException(
                    "명령 데이터가 비어 있습니다.", "command");

            string text = command.Trim();

            if (text.StartsWith("<") && text.EndsWith(">"))
                return ExtractXml(text, normalize);

            if (text.StartsWith("{") && text.EndsWith("}"))
                return ExtractJson(text, normalize);

            throw new FormatException(
                "지원되는 양식이 아닙니다.");
        }

        /// <summary>
        /// XML 명령에서 ParameterList를 추출한다.
        /// root 바로 아래 요소만 허용한다.
        /// </summary>
        private static ParameterList ExtractXml(
            string commandXml,
            bool normalize)
        {
            ParameterList result = new ParameterList();

            HashSet<string> names = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            XmlReaderSettings settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            };

            using (StringReader sr = new StringReader(commandXml))
            using (XmlReader reader = XmlReader.Create(sr, settings))
            {
                XDocument doc = XDocument.Load(reader);

                if (doc.Root == null ||
                    !string.Equals(
                        doc.Root.Name.LocalName,
                        "root",
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new FormatException(
                        "XML의 최상위 요소는 root여야 합니다.");
                }

                foreach (XElement element in doc.Root.Elements())
                {
                    if (element.HasElements)
                        throw new FormatException(
                            "중첩된 XML 요소는 지원하지 않습니다: "
                            + element.Name.LocalName);

                    AddParameter(
                        result,
                        names,
                        element.Name.LocalName,
                        element.Value,
                        normalize);
                }
            }

            return result;
        }

        /// <summary>
        /// JSON 명령에서 ParameterList를 추출한다.
        /// root 바로 아래 속성만 허용한다.
        /// </summary>
        private static ParameterList ExtractJson(
            string commandJson,
            bool normalize)
        {
            Dictionary<string, object> data =
                JsonTool.ToMap(commandJson);

            if (data == null)
                throw new FormatException(
                    "JSON의 최상위 값은 객체여야 합니다.");

            object rootValue = null;
            bool foundRoot = false;

            foreach (KeyValuePair<string, object> item in data)
            {
                if (!string.Equals(
                    item.Key,
                    "root",
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                if (foundRoot)
                    throw new FormatException(
                        "중복된 root 속성입니다.");

                foundRoot = true;
                rootValue = item.Value;
            }

            if (!foundRoot || data.Count != 1)
                throw new FormatException(
                    "JSON의 최상위 객체에는 root만 있어야 합니다.");

            Dictionary<string, object> root =
                rootValue as Dictionary<string, object>;

            if (root == null)
                throw new FormatException(
                    "root는 JSON 객체여야 합니다.");

            ParameterList result = new ParameterList();

            HashSet<string> names = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, object> item in root)
            {
                AddParameter(
                    result,
                    names,
                    item.Key,
                    ConvertValue(item.Value),
                    normalize);
            }

            return result;
        }

        /// <summary>
        /// ParameterList에 데이터를 추가한다.
        /// 대소문자를 구분하지 않고 중복 이름을 검사한다.
        /// </summary>
        private static void AddParameter(
            ParameterList result,
            HashSet<string> names,
            string name,
            string value,
            bool normalize)
        {
            if (normalize)
            {
                name = LangTool.Normalize(
                    name,
                    LangTool.CaseMode.Upper);
            }

            if (!names.Add(name))
                throw new FormatException(
                    "중복된 파라미터입니다: " + name);

            result.Add(new Parameter(
                name,
                false,
                null,
                value));
        }

        /// <summary>
        /// JSON 값을 문자열로 변환한다.
        /// 객체와 배열은 허용하지 않는다.
        /// </summary>
        private static string ConvertValue(object value)
        {
            if (value == null)
                return null;

            if (value is Dictionary<string, object> ||
                value is System.Collections.IList ||
                value is System.Collections.IDictionary)
            {
                throw new FormatException(
                    "중첩된 JSON 객체 또는 배열은 지원하지 않습니다.");
            }

            if (value is bool)
                return ((bool)value) ? "true" : "false";

            IFormattable formattable = value as IFormattable;

            if (formattable != null)
                return formattable.ToString(
                    null,
                    CultureInfo.InvariantCulture);

            return Convert.ToString(
                value,
                CultureInfo.InvariantCulture);
        }
    }
}

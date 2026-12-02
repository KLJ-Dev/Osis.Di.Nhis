using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace Osis.DI.Tools.Json
{
    public static class JsonTool
    {
        /// <summary>
        /// JSON 텍스트를 대소문자 구분 없이 Map 구조로 파싱합니다.
        /// 객체는 Dictionary&lt;string, object&gt;, 배열은 List&lt;object&gt; 로 변환됩니다.
        /// </summary>
        public static Dictionary<string, object> ToMap(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("json이 비어있거나 null입니다.", nameof(json));

            // 내부적으로 JToken 트리로 파싱
            var token = JToken.Parse(json);
            // 루트가 객체여야 Map으로 변환 가능
            if (token.Type != JTokenType.Object)
                throw new InvalidOperationException("최상위 JSON이 객체가 아닙니다.");

            // 재귀 변환 시작
            return ParseObject((JObject)token);
        }

        /// <summary>
        /// 주어진 json String을 들여쓰기 하여 반환한다.
        /// </summary>
        /// <param name="json">변환대상 json String</param>
        /// <returns></returns>
        public static string PrettyPrint(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return json;

            try
            {
                var parsed = JToken.Parse(json);
                return parsed.ToString(Formatting.Indented);
            }
            catch
            {
                // JSON이 아니면 원본 그대로
                return json;
            }
        }

        // JObject → Dictionary(case‐insensitive)
        private static Dictionary<string, object> ParseObject(JObject jo)
        {
            var dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (var prop in jo.Properties())
            {
                dict[prop.Name] = ParseToken(prop.Value);
            }
            return dict;
        }

        // JArray → List<object>, JValue → 해당 CLR 타입
        private static object ParseToken(JToken token)
        {
            switch (token.Type)
            {
                case JTokenType.Object:
                    return ParseObject((JObject)token);

                case JTokenType.Array:
                    var list = new List<object>();
                    foreach (var item in (JArray)token)
                        list.Add(ParseToken(item));
                    return list;

                case JTokenType.Integer:
                    return token.Value<long>();

                case JTokenType.Float:
                    return token.Value<double>();

                case JTokenType.String:
                    return token.Value<string>();

                case JTokenType.Boolean:
                    return token.Value<bool>();

                case JTokenType.Null:
                case JTokenType.Undefined:
                    return null;

                default:
                    // Date, Bytes 등 필요 시 확장
                    return token.ToString();
            }
        }
    }
}

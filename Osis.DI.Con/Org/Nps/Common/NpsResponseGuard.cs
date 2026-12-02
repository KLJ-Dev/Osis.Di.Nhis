using System;
using System.Collections.Generic;
namespace Osis.DI.Con.Nps
{
    internal static class NpsResponseGuard
    {
        internal static List<object> ReadRows(string response, int datasetIndex, string stage)
        {
            if (string.IsNullOrWhiteSpace(response))
                throw new InvalidOperationException("NPS " + stage + ": 응답이 비어 있습니다.");
            Dictionary<string, object> root;
            try { root = Osis.DI.Tools.Json.JsonTool.ToMap(response); }
            catch (Exception)
            {
                throw new InvalidOperationException("NPS " + stage + ": JSON 응답을 해석할 수 없습니다.");
            }
            object value;
            if (root == null || !root.TryGetValue("Datasets", out value))
                throw new InvalidOperationException("NPS " + stage + ": Datasets가 없습니다.");
            List<object> datasets = value as List<object>;
            if (datasets == null || datasetIndex < 0 || datasetIndex >= datasets.Count)
                throw new InvalidOperationException("NPS " + stage + ": 데이터셋 위치 또는 형식이 올바르지 않습니다.");
            Dictionary<string, object> dataset = datasets[datasetIndex] as Dictionary<string, object>;
            if (dataset == null || !dataset.TryGetValue("Rows", out value))
                throw new InvalidOperationException("NPS " + stage + ": Rows가 없습니다.");
            List<object> rows = value as List<object>;
            if (rows == null)
                throw new InvalidOperationException("NPS " + stage + ": Rows 형식이 올바르지 않습니다.");
            foreach (object row in rows)
                if (!(row is Dictionary<string, object>))
                    throw new InvalidOperationException("NPS " + stage + ": 행 형식이 올바르지 않습니다.");
            return rows;
        }

        /// <summary>
        /// 사업장 전환 HAR의 응답은 최상위 dsResult 객체가 아닌
        /// Datasets[].id == dsResult / Rows[0].STATUS 형태다.
        /// </summary>
        internal static bool ValidateNexacroSuccess(string response, string stage)
        {
            if (string.IsNullOrWhiteSpace(response))
                throw new InvalidOperationException("NPS " + stage + ": 응답이 비어 있습니다.");
            Dictionary<string, object> root;
            try { root = Osis.DI.Tools.Json.JsonTool.ToMap(response); }
            catch (Exception) { throw new InvalidOperationException("NPS " + stage + ": JSON 응답이 아닙니다."); }
            object datasetValue;
            if (root == null || !root.TryGetValue("Datasets", out datasetValue))
                throw new InvalidOperationException("NPS " + stage + ": Datasets가 없습니다.");
            List<object> datasets = datasetValue as List<object>;
            if (datasets == null) throw new InvalidOperationException("NPS " + stage + ": 데이터셋 형식 오류.");
            foreach (object entry in datasets)
            {
                Dictionary<string, object> dataset = entry as Dictionary<string, object>;
                if (dataset == null || !string.Equals(ReadOptional(dataset, "id"), "dsResult", StringComparison.Ordinal))
                    continue;
                object rowsValue;
                if (!dataset.TryGetValue("Rows", out rowsValue)) break;
                List<object> rows = rowsValue as List<object>;
                if (rows == null || rows.Count == 0) break;
                Dictionary<string, object> row = rows[0] as Dictionary<string, object>;
                string status = ReadOptional(row, "STATUS");
                if (!string.Equals(status, "C", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("NPS " + stage + ": 서버 STATUS가 정상(C)이 아닙니다.");
                return true;
            }
            throw new InvalidOperationException("NPS " + stage + ": dsResult.STATUS를 찾지 못했습니다.");
        }

        private static string ReadOptional(Dictionary<string, object> source, string key)
        {
            object value;
            return source != null && source.TryGetValue(key, out value) && value != null
                ? value.ToString() : null;
        }

        internal static string ReadString(Dictionary<string, object> row, string name)
        {
            object value;
            if (row == null || !row.TryGetValue(name, out value) || value == null)
                throw new InvalidOperationException("NPS 응답에 값이 없거나 null입니다: " + name);
            // Empty strings remain allowed, as in the original request construction.
            return value.ToString();
        }

        internal static string RequiredString(Dictionary<string, object> row, string name)
        {
            object value;
            if (row == null || !row.TryGetValue(name, out value) || value == null ||
                string.IsNullOrWhiteSpace(value.ToString()))
                throw new InvalidOperationException("NPS 응답에 필수 값이 없습니다: " + name);
            return value.ToString();
        }

        internal static Dictionary<string, object> ReadBusiness(string response, string requestedNumber)
        {
            List<object> rows = ReadRows(response, 0, "사업장 정보 조회");
            if (rows.Count != 1)
                throw new InvalidOperationException("NPS 사업장 정보가 한 건으로 확인되지 않습니다.");
            Dictionary<string, object> row = (Dictionary<string, object>)rows[0];
            string actual = RequiredString(row, "bplcMngNo").Trim().Replace("-", "");
            string expected = Login.NormalizeManagementNumber(requestedNumber);
            if (!string.Equals(actual, expected, StringComparison.Ordinal))
                throw new InvalidOperationException("NPS 응답의 사업장관리번호가 요청한 사업장과 일치하지 않습니다.");
            RequiredString(row, "ntpsBplcNm");
            return row;
        }

        internal static string ClientTimeOffset(string serverTime)
        {
            long value;
            if (!long.TryParse(serverTime, out value) || value < long.MinValue + 60000)
                throw new InvalidOperationException("NPS ediLatestServerTime 쿠키가 올바른 정수가 아닙니다.");
            return (value - 60000).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}

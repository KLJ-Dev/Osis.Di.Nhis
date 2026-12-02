using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.VisualBasic.FileIO;

namespace Osis.DI.Tools.SSV
{
    public static class SsvCsvHelper
    {
        // SSV 제어문자
        private const char RS = '\u001E'; // 레코드 구분 (Record Separator)
        private const char US = '\u001F'; // 필드 구분 (Unit Separator)
        private const char ETX = '\u0003'; // 넥사크로에서 null 표현

        /// <summary>
        /// SSV 문자열을 CSV 문자열로 단순 변환합니다.
        /// 규칙: RS(0x1E) -> \r\n, US(0x1F) -> ',', ETX(0x03) -> null 대체 문자열
        /// </summary>
        public static string ConvertSsvToCsv(string ssv, string nullReplacement = "")
        {
            if (ssv == null) return string.Empty;

            // 1) null 토큰(ETX) 처리: nullReplacement로 치환 (기본: 빈칸)
            string s = ssv.Replace(ETX.ToString(), nullReplacement);

            // 2) 레코드/필드 구분자 치환
            s = s.Replace(RS, '\n');     // 줄바꿈 (Windows 호환 위해 마지막에 Normalize)
            s = s.Replace(US, ',');      // 쉼표

            // 3) 줄바꿈 정규화 (\r\n)
            s = s.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", Environment.NewLine);

            // 4) CSV 안전화
            using (var sr = new StringReader(s))
            using (var sw = new StringWriter())
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    var cols = line.Split(',');
                    for (int i = 0; i < cols.Length; i++)
                    {
                        var v = cols[i];
                        bool mustQuote =
                            v.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;

                        if (mustQuote)
                        {
                            v = v.Replace("\"", "\"\""); // CSV 이스케이프
                            v = "\"" + v + "\"";
                        }
                        cols[i] = v;
                    }
                    sw.WriteLine(string.Join(",", cols));
                }
                return sw.ToString();
            }
        }

        /// <summary>
        /// CSV 문자열을 TextFieldParser로 읽어 DataTable로 변환 (첫 줄=헤더 가정)
        /// </summary>
        public static DataTable CsvToDataTable(string csv)
        {
            var dt = new DataTable();

            using (var sr = new StringReader(csv))
            using (var parser = new TextFieldParser(sr))
            {
                parser.SetDelimiters(new[] { "," });
                parser.HasFieldsEnclosedInQuotes = true;
                parser.TrimWhiteSpace = false;

                bool headerProcessed = false;
                while (!parser.EndOfData)
                {
                    string[] fields = parser.ReadFields();

                    if (!headerProcessed)
                    {
                        foreach (var h in fields)
                        {
                            var colName = string.IsNullOrEmpty(h) ? "Column" + dt.Columns.Count : h;
                            if (dt.Columns.Contains(colName))
                                colName = colName + "_" + dt.Columns.Count;

                            dt.Columns.Add(colName);
                        }
                        headerProcessed = true;
                    }
                    else
                    {
                        var row = dt.NewRow();
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            row[i] = (i < fields.Length) ? (object)fields[i] : DBNull.Value;
                        }
                        dt.Rows.Add(row);
                    }
                }
            }
            return dt;
        }

        // =========================
        // 아래부터 "더 안전한 버전"
        // =========================

        /// <summary>
        /// SSV 전체를 안전하게 파싱하여 DataSet으로 반환합니다.
        /// - RS(0x1E)는 개행으로만 치환
        /// - US(0x1F)는 필드 구분자로 유지 (TextFieldParser.Delimiters = "\u001F")
        /// - "_RowType_"로 컬럼 스키마 구성
        /// - "N"으로 시작하는 행은 데이터로 적재 (첫 필드 'N'은 건너뜀)
        /// - 메타/헤더(SSV:UTF-8, ErrorCode:int=0, ErrorMsg:string=ok ...)는 "__meta" 테이블에 보관
        /// - 여러 Dataset:... 블록을 각각 DataTable로 생성
        /// </summary>
        public static DataSet SsvToDataSet(string ssv)
        {
            if (ssv == null) throw new ArgumentNullException("ssv");

            string normalized = NormalizeForLineParsing(ssv);

            var ds = new DataSet("SSV");
            var meta = CreateMetaTable();
            ds.Tables.Add(meta);

            DataTable current = null;
            List<string> colNames = null;
            List<string> colTypes = null;

            using (var sr = new StringReader(normalized))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrEmpty(line))
                        continue;

                    // 1) Dataset 시작
                    if (StartsWith(line, "Dataset:"))
                    {
                        current = CreateNextTable(ds, GetNameAfterColon(line));
                        colNames = null;
                        colTypes = null;
                        continue;
                    }

                    // 2) _RowType_ (컬럼 스키마)
                    if (StartsWith(line, "_RowType_"))
                    {
                        EnsureInDataset(current, "컬럼 정의 전에 Dataset이 없습니다.");
                        ParseRowTypeLine(line, out colNames, out colTypes);
                        ApplyColumnsAndTypes(current, colNames, colTypes);
                        continue;
                    }

                    // 3) 데이터 행 (N …)
                    if (current != null && colNames != null && line.Length > 0 && line[0] == 'N')
                    {
                        string[] fields = ParseFieldsWithTFP(line, new[] { US.ToString() });
                        AddDataRow(current, colNames.Count, fields, 1); // 첫 필드 'N' 스킵
                        continue;
                    }

                    // 4) 메타/헤더 처리
                    HandleMeta(meta, line);
                }
            }

            return ds;
        }

        // --- 내부 유틸 ---

        private static string NormalizeForLineParsing(string ssv)
        {
            // RS만 줄바꿈으로, US/ETX는 유지
            var s = ssv.Replace("\r\n", "\n").Replace("\r", "\n");
            s = s.Replace(RS, '\n');
            return s;
        }

        private static bool StartsWith(string s, string prefix)
        {
            return s.Length >= prefix.Length && s.IndexOf(prefix, StringComparison.Ordinal) == 0;
        }

        private static string GetNameAfterColon(string s)
        {
            int idx = s.IndexOf(':');
            return (idx >= 0 && idx + 1 < s.Length) ? s.Substring(idx + 1) : "Dataset";
        }

        private static DataTable CreateMetaTable()
        {
            var t = new DataTable("__meta");
            t.Columns.Add("Key", typeof(string));
            t.Columns.Add("Type", typeof(string));
            t.Columns.Add("Value", typeof(string));
            return t;
        }

        private static DataTable CreateNextTable(DataSet ds, string datasetName)
        {
            var t = new DataTable(datasetName);
            ds.Tables.Add(t);
            return t;
        }

        private static void EnsureInDataset(DataTable current, string messageIfNull)
        {
            if (current == null) throw new InvalidOperationException(messageIfNull);
        }

        private static void ParseRowTypeLine(string line, out List<string> names, out List<string> types)
        {
            names = new List<string>();
            types = new List<string>();

            // "_RowType_" + US + "COL:TYPE" + US + ...
            var fields = ParseFieldsWithTFP(line, new[] { US.ToString() });

            for (int i = 0; i < fields.Length; i++)
            {
                if (i == 0) continue; // "_RowType_" 토큰

                string f = fields[i];
                int colon = f.IndexOf(':');
                if (colon >= 0)
                {
                    names.Add(f.Substring(0, colon));
                    types.Add(f.Substring(colon + 1));
                }
                else
                {
                    names.Add(f);
                    types.Add(null);
                }
            }
        }

        private static void ApplyColumnsAndTypes(DataTable t, List<string> names, List<string> types)
        {
            for (int i = 0; i < names.Count; i++)
            {
                var c = t.Columns.Add(names[i], typeof(string)); // 일단 string으로 적재
                if (types != null && i < types.Count && types[i] != null)
                {
                    c.ExtendedProperties["ssvType"] = types[i]; // 예: "string(10)", "datetime(7)" 등
                }
            }
        }

        private static string[] ParseFieldsWithTFP(string line, string[] delimiters)
        {
            using (var sr = new StringReader(line))
            using (var parser = new TextFieldParser(sr))
            {
                parser.HasFieldsEnclosedInQuotes = false; // SSV는 인용부호를 거의 쓰지 않음
                parser.SetDelimiters(delimiters);
                parser.TrimWhiteSpace = false;

                if (!parser.EndOfData)
                {
                    var fields = parser.ReadFields() ?? new string[0];
                    // ETX null 처리: 필드 내 ETX가 있으면 null(빈문자열)로 치환
                    for (int i = 0; i < fields.Length; i++)
                    {
                        if (fields[i] != null && fields[i].IndexOf(ETX) >= 0)
                        {
                            fields[i] = fields[i].Replace(ETX.ToString(), string.Empty);
                        }
                    }
                    return fields;
                }
            }
            return new string[0];
        }

        private static void AddDataRow(DataTable t, int expectedCols, string[] fields, int startIndex)
        {
            var r = t.NewRow();
            int colIndex = 0;

            for (int i = startIndex; i < fields.Length && colIndex < expectedCols; i++, colIndex++)
            {
                var v = fields[i];

                // v가 빈문자열이면 DBNull로 (ETX→빈문자열 치환 정책)
                if (string.IsNullOrEmpty(v))
                    r[colIndex] = DBNull.Value;
                else
                    r[colIndex] = v;
            }

            // 부족한 컬럼은 DBNull
            while (colIndex < expectedCols)
            {
                r[colIndex++] = DBNull.Value;
            }

            t.Rows.Add(r);
        }

        private static void HandleMeta(DataTable meta, string line)
        {
            int colon = line.IndexOf(':');
            int eq = line.IndexOf('=');

            // K:Type=Value
            if (colon >= 0 && eq > colon)
            {
                string key = line.Substring(0, colon);
                string type = line.Substring(colon + 1, eq - (colon + 1));
                string val = (eq + 1 < line.Length) ? line.Substring(eq + 1) : string.Empty;
                meta.Rows.Add(key, type, val);
                return;
            }

            // K=Value
            if (eq >= 0)
            {
                string key = line.Substring(0, eq);
                string val = (eq + 1 < line.Length) ? line.Substring(eq + 1) : string.Empty;
                meta.Rows.Add(key, null, val);
                return;
            }

            // K:Value
            if (colon >= 0)
            {
                string key = line.Substring(0, colon);
                string val = (colon + 1 < line.Length) ? line.Substring(colon + 1) : string.Empty;
                meta.Rows.Add(key, null, val);
                return;
            }

            // 그 외는 메타로 취급하지 않음
        }
        public static string[] SplitSSV(string ssvString)
        {
            char SectionDelimiter = '\u001E';
            return ssvString.Split(SectionDelimiter);
        }
    }
}

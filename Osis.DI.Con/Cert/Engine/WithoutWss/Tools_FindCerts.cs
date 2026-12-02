using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Osis.DI.Con.Cert.Engine.WithoutWss
{
    public static class Tools_FindCerts
    {
        /*
            Anysign4pc.js -> xcrypto.js 출처 OID 구분

        // 200005.x.x.x (KISA)
            1.2.410.200005.1.1.1 : 범용개인
            1.2.410.200005.1.1.2 : 은행기업
            1.2.410.200005.1.1.4 : 은행개인
            1.2.410.200005.1.1.5 : 범용기업
            1.2.410.200005.1.1.6 : 용도제한용
            1.2.410.200005.1.1.6.1 : 기업뱅킹
            1.2.410.200005.1.1.6.2 : 신용카드

        // 200004.5.1.x.x (yessign)
            1.2.410.200004.5.1.1.5 : 범용개인
            1.2.410.200004.5.1.1.7 : 범용기업
            1.2.410.200004.5.1.1.9 : 증권/보험용
            1.2.410.200004.5.1.1.9.2 : 신용카드

        // 200004.5.4.x.x (CrossCert)
            1.2.410.200004.5.4.1.1 : 범용개인
            1.2.410.200004.5.4.1.2 : 범용기업
            1.2.410.200004.5.4.1.101 : 은행개인
            1.2.410.200004.5.4.1.102 : 증권거래용
            1.2.410.200004.5.4.1.103 : 신용카드
            1.2.410.200004.5.4.1.104 : 전자민원용

          // 200004.5.2.x.x (SignKorea)
            1.2.410.200004.5.2.1.1 : 범용기업
            1.2.410.200004.5.2.1.2 : 범용개인
            1.2.410.200004.5.2.1.7.1 : 은행개인
            1.2.410.200004.5.2.1.7.2 : 증권/보험용
            1.2.410.200004.5.2.1.7.3 : 신용카드

          // 200012.x.x (KFTC)
            1.2.410.200012.1.1.1 : 범용개인
            1.2.410.200012.1.1.3 : 범용기업
            1.2.410.200012.1.1.101 : 은행개인
            1.2.410.200012.1.1.105 : 신용카드
         */


        private static readonly string DateFormat = "yyyy-MM-dd";

        public static string GetHardDiskCertLists()
        {
            return FindCertsInHarddisk();
        }

        public static string GetMovableDiskCertLists(string movablePath)
        {
            return FindCertsInMovabledisk(movablePath);
        }

        public static string FindCertsInHarddisk()
        {
            string result = string.Empty;
            string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string locallowCrossCertPath = Path.GetFullPath(Path.Combine(localAppDataPath, "..", "LocalLow", "NPKI", "CrossCert", "USER"));
            string locallowINIPASSPath = Path.GetFullPath(Path.Combine(localAppDataPath, "..", "LocalLow", "NPKI", "INIPASS", "USER"));
            string locallowKICAPath = Path.GetFullPath(Path.Combine(localAppDataPath, "..", "LocalLow", "NPKI", "KICA", "USER"));
            string locallowKISAPath = Path.GetFullPath(Path.Combine(localAppDataPath, "..", "LocalLow", "NPKI", "KISA", "USER"));
            string locallowNCASignPath = Path.GetFullPath(Path.Combine(localAppDataPath, "..", "LocalLow", "NPKI", "NCASign", "USER"));
            string locallowSignKoreaPath = Path.GetFullPath(Path.Combine(localAppDataPath, "..", "LocalLow", "NPKI", "SignKorea", "USER"));
            string locallowTradeSignPath = Path.GetFullPath(Path.Combine(localAppDataPath, "..", "LocalLow", "NPKI", "TradeSign", "USER"));
            string locallowYesSignPath = Path.GetFullPath(Path.Combine(localAppDataPath, "..", "LocalLow", "NPKI", "yessign", "USER"));

            try
            {
                result = GetCertsInfo(locallowCrossCertPath);
                result += GetCertsInfo(locallowINIPASSPath);
                result += GetCertsInfo(locallowKICAPath);
                result += GetCertsInfo(locallowKISAPath);
                result += GetCertsInfo(locallowNCASignPath);
                result += GetCertsInfo(locallowSignKoreaPath);
                result += GetCertsInfo(locallowTradeSignPath);
                result += GetCertsInfo(locallowYesSignPath);
            }
            catch 
            {
                throw;
            }
            return result;
        }

        public static string FindCertsInMovabledisk(string movablePath)
        {
            string result = string.Empty;
            try
            {
                result = GetCertsInfo(movablePath);                
            }
            catch
            {
                throw;
            }
            return result;
        }

        public static List<string> FindCertsInPath(string path)
        {
            List<string> certificates = new List<string>();
            if (Directory.Exists(path))
            {
                foreach (var dir in Directory.GetDirectories(path))
                {
                    certificates.AddRange(FindCertsInDir(dir));
                }
            }
            return certificates;
        }

        public static List<string> FindCertsInDir(string dir)
        {
            List<string> certificates = new List<string>();

            foreach (var file in Directory.EnumerateFiles(dir, "*.der", SearchOption.AllDirectories))
            {
                certificates.Add(file);
            }

            return certificates;
        }

        private static string ConvertSerialToHex(string serial)
        {
            // 이미 16진수일 수 있음
            if (System.Text.RegularExpressions.Regex.IsMatch(serial, "^[0-9A-F]+$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                return serial;

            try
            {
                var bytes = System.Numerics.BigInteger.Parse(serial).ToByteArray();
                Array.Reverse(bytes);
                return BitConverter.ToString(bytes).Replace("-", "");
            }
            catch
            {
                return serial;
            }
        }

        public static string FindKeyFileSameDir(string derFilePath)
        {
            try
            {
                FileInfo derFile = new FileInfo(derFilePath);
                DirectoryInfo dir = derFile.Directory;

                if (dir != null && dir.Exists)
                {
                    FileInfo[] keyFiles = dir.GetFiles("*.key", SearchOption.TopDirectoryOnly);

                    if (keyFiles.Length > 0)
                    {
                        return keyFiles[0].FullName;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("파일 검색 중 오류 발생: " + ex.Message, ex);
            }

            return "";
        }

        //  경로 주면 하위 디렉터리는 모두 인증서로 인식하고 정보 추출해낸다.
        private static string GetCertsInfo(string certdir)
        {
            StringBuilder result = new StringBuilder();
            List<string> certificates = new List<string>();
            try
            {
                var dirList = FindCertsInPath(certdir);
                if (dirList.Count == 0)
                {
                    return "";
                }

                //  하위 디렉터리가 있다면 전부 인증서 폴더들로 판단.
                certificates.AddRange(dirList);

                foreach (var certPath in certificates)
                {
                    try
                    {
                        //  유효기간 검증은 CertForm에서 취소선 추가하지만 그냥 여기서 내보내지를 말자
                        X509Certificate2 cert = new X509Certificate2(certPath);
                        string subject = cert.Subject;
                        string sep = "";

                        // 🔹 만료 인증서는 스킵
                        if (cert.NotAfter < DateTime.Now)
                            continue;

                        //  정책 OID 추출
                        var oids = Osis.DI.Tools.Sign.SignTool.GetPolicyOids(cert);

                        if (!ConvertPolicy(oids[0], out sep))
                        {
                            //  맞는 정책 OID 없으면 그냥 subject 읽고 정한다.
                            foreach (var s in subject.Split(','))
                            {
                                if (s.Contains("OU="))
                                {
                                    if (s.ToLower().Contains("personal"))
                                    {
                                        sep = "개인";
                                        break;
                                    }
                                    else if (s.ToLower().Contains("corporation"))
                                    {
                                        sep = "기업";
                                        break;
                                    }
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(sep)) continue;

                        string issuer = cert.Issuer;
                        string issuerName = "";
                        foreach (var s in issuer.Split(','))
                        {
                            if (s.Contains("CN="))
                            {
                                issuerName = s.Split('=')[1].Trim();
                                break;
                            }
                        }

                        string serialNumber = ConvertSerialToHex(cert.SerialNumber);

                        result.Append("0$").Append(sep).Append("$")
                              .Append(subject).Append("$").Append(issuerName).Append("$")
                              .Append(cert.NotAfter.ToString(DateFormat)).Append("$")
                              .Append(issuer).Append("$").Append(serialNumber).Append("$")
                              .Append(certPath).Append("\t\n");
                    }
                    catch { /* 무시하고 다음 */ }
                }
                return result.ToString();
            }
            catch
            {
                throw;
            }
        }

        private static bool ConvertPolicy(string oid, out string policy)
        {
            policy = null;

            if (string.IsNullOrWhiteSpace(oid))
                return false;

            oid = oid.Trim();

            //  출처:total.comwel.or.kr - xcrypto_min.js
            switch (oid)
            {
                // -----------------------------
                // KISA (1.2.410.200005.x.x.x)
                // -----------------------------
                case "1.2.410.200005.1.1.1": policy = "은행개인"; return true;
                case "1.2.410.200005.1.1.2": policy = "은행기업"; return true;
                case "1.2.410.200005.1.1.4": policy = "은행개인"; return true;
                case "1.2.410.200005.1.1.5": policy = "범용기업"; return true;
                case "1.2.410.200005.1.1.6": policy = "용도제한용"; return true;
                case "1.2.410.200005.1.1.6.1": policy = "기업뱅킹"; return true;
                case "1.2.410.200005.1.1.6.2": policy = "신용카드"; return true;
                case "1.2.410.200005.1.1.6.8": policy = "은행기업"; return true;

                // -----------------------------
                // Yessign (1.2.410.200004.5.1.x.x)
                // -----------------------------
                case "1.2.410.200004.5.1.1.1": policy = "공공용"; return true;
                case "1.2.410.200004.5.1.1.5": policy = "범용개인"; return true;
                case "1.2.410.200004.5.1.1.6": policy = "범용기업"; return true;
                case "1.2.410.200004.5.1.1.7": policy = "상업용"; return true;
                case "1.2.410.200004.5.1.1.8": policy = "상업용"; return true;
                case "1.2.410.200004.5.1.1.9": policy = "증권/보험용"; return true;
                case "1.2.410.200004.5.1.1.9.2": policy = "신용카드"; return true;

                // -----------------------------
                // CrossCert (1.2.410.200004.5.4.x.x)
                // -----------------------------
                case "1.2.410.200004.5.4.1.1": policy = "범용개인"; return true;
                case "1.2.410.200004.5.4.1.2": policy = "범용기업"; return true;
                case "1.2.410.200004.5.4.1.101": policy = "은행개인"; return true;
                case "1.2.410.200004.5.4.1.102": policy = "증권거래용"; return true;
                case "1.2.410.200004.5.4.1.103": policy = "신용카드"; return true;
                case "1.2.410.200004.5.4.1.104": policy = "전자민원용"; return true;

                // -----------------------------
                // SignKorea (1.2.410.200004.5.2.x.x)
                // -----------------------------
                case "1.2.410.200004.5.2.1.1": policy = "범용기업"; return true;
                case "1.2.410.200004.5.2.1.2": policy = "범용개인"; return true;
                case "1.2.410.200004.5.2.1.7.1": policy = "은행개인"; return true;
                case "1.2.410.200004.5.2.1.7.2": policy = "증권/보험용"; return true;
                case "1.2.410.200004.5.2.1.7.3": policy = "신용카드"; return true;

                // -----------------------------
                // KFTC (1.2.410.200012.x.x)
                // -----------------------------
                case "1.2.410.200012.1.1.1": policy = "범용개인"; return true;
                case "1.2.410.200012.1.1.3": policy = "범용기업"; return true;
                case "1.2.410.200012.1.1.101": policy = "은행개인"; return true;
                case "1.2.410.200012.1.1.105": policy = "신용카드"; return true;

                default:
                    return false;
            }
        }

    }
}


using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Osis.DI.Tools.Sign
{
    /// <summary>기관별 인증서 서명 어댑터. 기존 SignTool을 재사용하며 Con 타입을 참조하지 않는다.</summary>
    public static class LoginSignTool
    {
        /// <summary>기존 Hometax 인증서 서명 처리를 Tools에서 제공한다. UI와 기관 HTTP 요청에 의존하지 않는다.</summary>
        public static List<object> CreateHometaxParameters(string pkcEncSsn, string pubCKeyPath, string pvCKeyPath, string password)
        {
            var resultList = new List<object>();
            try
            {
                // 1) serial 얻어오기
                string serialHex = string.Empty;
                string certExt = Path.GetExtension(pubCKeyPath).ToLowerInvariant();
                if (certExt == ".pfx" || certExt == ".p12")
                {
                    serialHex = SignTool.GetSerialNumber(pubCKeyPath, password, true);
                }
                else if (certExt == ".der")
                {
                    serialHex = SignTool.GetSerialNumber(pubCKeyPath, true);
                }

                // 2) yyyyMMddHHmmss 형식의 현재 시간
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");

                // 3) pkcEncSsn 값 전자서명
                byte[] signBytes = certExt == ".pfx" || certExt == ".p12"
                    ? SignTool.SignWithPfx(pubCKeyPath, password, pkcEncSsn)
                    : SignTool.Sign(pvCKeyPath, password, pkcEncSsn);
                string signValue = Convert.ToBase64String(signBytes);

                // 4) logSgnt 조합 후 Base64 인코딩
                string rawLogSgnt = $"{pkcEncSsn}${serialHex}${timestamp}${signValue}";
                string logSgnt = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(rawLogSgnt));

                // 5) cert: 공개키를 PEM 포맷으로
                string cert;
                if (certExt == ".pfx" || certExt == ".p12")
                {
                    // 기존 DER 흐름과 동일하게 X.509 CERTIFICATE PEM을 제출한다.
                    var x509 = new X509Certificate2(pubCKeyPath, password);
                    try
                    {
                        string encoded = Convert.ToBase64String(x509.Export(X509ContentType.Cert),
                            Base64FormattingOptions.InsertLineBreaks).Replace("\r\n", "\n");
                        cert = "-----BEGIN CERTIFICATE-----\n" + encoded + "\n-----END CERTIFICATE-----\n";
                    }
                    finally { x509.Reset(); }
                }
                else cert = SignTool.PublicKeyToPem(pubCKeyPath);

                // 6) randomEnc 생성
                string randomEnc = certExt == ".pfx" || certExt == ".p12"
                    ? Convert.ToBase64String(SignTool.ExtractVidRandomFromPfx(pubCKeyPath, password))
                    : SignTool.GetRValue(pvCKeyPath, password);

                // 결과 리스트에 추가
                resultList.Add(logSgnt);
                resultList.Add(cert);
                resultList.Add(randomEnc);
            }
            catch
            {
                throw;
            }

            return resultList;
        }

        /// <summary>기존 Nps 인증서 서명 처리를 Tools에서 제공한다. UI와 기관 HTTP 요청에 의존하지 않는다.</summary>
        public static void CreateNpsSignature(string certinfo, string certpw, string signdata, out string sign_msg, out string vidrandom)
        {
            string sign = string.Empty;
            string vidr = string.Empty;
            try
            {
                byte[] signBytes = null;
                string certExt = Path.GetExtension(certinfo).ToLowerInvariant();

                if (certExt == ".pfx" || certExt == ".p12")
                {
                    if (SignTool.VerifyPfxPassword(certinfo, certpw))
                    {
                        signBytes = SignTool.SignDataCmsWithPfx(certinfo, certpw, signdata);

                        //  pfx의 경우 Vid_Random(OID:1.2.410.200004.10.1.1.3) 값이 비밀번호로 복호화 해야추출되는[PrivateKeyInfo.Attributes]에 숨어있다.
                        var vidrandombytes = Osis.DI.Tools.Sign.SignTool.ExtractVidRandomFromPfx(certinfo, certpw);
                        vidr = Convert.ToBase64String(vidrandombytes);
                    }
                    else
                    {
                        throw new Exception("비밀번호가 옳지 않습니다.");
                    }
                }
                else if (certExt == ".der")
                {
                    //  .der 경로와 비번을 주면 거기에 맞는 .ket 파일의 경로를 추출한다.
                    string keypath = Tools.Sign.SignTool.FindKeyFile(certinfo, certpw);

                    if (SignTool.VerifyPrivateKeyPassword(keypath, certpw))
                    {
                        if (SignTool.IsKeyPairMatch(certinfo, keypath, certpw))
                        {
                            signBytes = SignTool.SignDataCms(certinfo, keypath, certpw, signdata);
                            var vidrandombytes = Osis.DI.Tools.Sign.SignTool.ExtractVidRandomFromPkcs8(keypath, certpw);
                            vidr = Convert.ToBase64String(vidrandombytes);
                        }
                        else
                        {
                            throw new Exception("공개키와 개인키의 짝이 맞지 않습니다.");
                        }
                    }
                    else
                    {
                        throw new Exception("비밀번호가 옳지 않습니다.");
                    }
                }
                if (signBytes == null || signBytes.Length == 0 || string.IsNullOrEmpty(vidr))
                    throw new InvalidOperationException("지원하는 인증서(.der/.pfx/.p12)와 VID Random 값을 확인해 주세요.");
                sign = Convert.ToBase64String(signBytes);
            }
            catch
            {
                throw;
            }
            sign_msg = sign;
            vidrandom = vidr;
        }

        /// <summary>기존 Comwel 인증서 서명 처리를 Tools에서 제공한다. UI와 기관 HTTP 요청에 의존하지 않는다.</summary>
        public static void CreateComwelSignature(string certinfo, string certpw, string signdata, string certpem, string id_num, out string sign_msg, out string vid_msg)
        {
            string sign = string.Empty;
            string vid = string.Empty;
            try
            {
                byte[] signBytes = null;
                string certExt = Path.GetExtension(certinfo).ToLowerInvariant();
                if (certExt == ".pfx" || certExt == ".p12")
                {
                    if (SignTool.VerifyPfxPassword(certinfo, certpw))
                    {
                        signBytes = SignTool.SignDataCmsWithPfx(certinfo, certpw, signdata);
                        vid = new VidCreater().CreateVid(certinfo, certpw, id_num, certpem);
                    }
                    else
                    {
                        throw new Exception("비밀번호가 옳지 않습니다.");
                    }
                }
                else if (certExt == ".der")
                {
                    string priPath = Osis.DI.Tools.Sign.SignTool.FindKeyFile(certinfo, certpw);
                    if (SignTool.VerifyPrivateKeyPassword(priPath, certpw))
                    {
                        if (SignTool.IsKeyPairMatch(certinfo, priPath, certpw))
                        {
                            signBytes = SignTool.SignDataCms(certinfo, priPath, certpw, signdata);
                            vid = new VidCreater().CreateVid(priPath, certinfo, certpw, id_num, certpem);
                        }
                        else
                        {
                            throw new Exception("공개키와 개인키의 짝이 맞지 않습니다.");
                        }
                    }
                    else
                    {
                        throw new Exception("비밀번호가 옳지 않습니다.");
                    }
                }

                if (signBytes == null || signBytes.Length == 0 || string.IsNullOrEmpty(vid))
                    throw new InvalidOperationException("지원하는 인증서(.der/.pfx/.p12)와 VID 값을 확인해 주세요.");

                // 서명값은 hex로 변경한다.
                sign = BitConverter.ToString(signBytes).Replace("-", "");
            }
            catch
            {
                throw;
            }
            sign_msg = sign;
            vid_msg = vid;
        }

        /// <summary>인증서와 암호를 확인하고 DER의 개인키 경로 또는 PFX 경로를 반환한다.</summary>
        public static string ValidateCertificate(string certInfo, string certPw)
        {
            if (string.IsNullOrWhiteSpace(certInfo))
                throw new ArgumentException("인증서 경로가 필요합니다.", "certInfo");
            if (string.IsNullOrWhiteSpace(certPw))
                throw new ArgumentException("인증서 암호가 필요합니다.", "certPw");
            if (!File.Exists(certInfo))
                throw new FileNotFoundException("인증서 파일이 없습니다.", certInfo);
            string ext = Path.GetExtension(certInfo).ToLowerInvariant();
            if (ext == ".der")
            {
                string key = SignTool.FindKeyFile(certInfo, certPw);
                if (string.IsNullOrEmpty(key))
                    throw new InvalidOperationException("인증서에 대응하는 개인키 파일이 없습니다.");
                if (!SignTool.VerifyPrivateKeyPassword(key, certPw) || !SignTool.IsKeyPairMatch(certInfo, key, certPw))
                    throw new InvalidOperationException("인증서와 개인키 또는 비밀번호 검증에 실패했습니다.");
                return key;
            }
            if (ext != ".pfx" && ext != ".p12")
                throw new NotSupportedException(".der, .pfx, .p12 인증서만 지원합니다.");
            if (!SignTool.VerifyPfxPassword(certInfo, certPw))
                throw new InvalidOperationException("PFX 인증서 비밀번호 검증에 실패했습니다.");
            return certInfo;
        }
    }
}

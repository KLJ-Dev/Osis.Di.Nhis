using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509.Store;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography.Pkcs;


namespace Osis.DI.Tools.Sign
{
    public class SignParser
    {
        static readonly DerObjectIdentifier OID_VID =
       new DerObjectIdentifier("1.2.410.200004.10.1.1.3");

        //  서명 문자열을 분석한다.
        public static byte[] AnalyzeSignedMsg(string signedMsg, string pfxPath, string password, out string info)
        {
            var sb = new StringBuilder();
            info = string.Empty;

            try
            {
                // 0) 입력 로드
                byte[] blob = LoadBytesSmart(signedMsg);
                sb.AppendLine($"[+] Input bytes: {blob.Length} bytes");

                // 1) PFX 로드
                var pfx = new X509Certificate2(
                    pfxPath, password,
                    X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);
                sb.AppendLine($"[+] PFX Subject : {pfx.Subject}");
                sb.AppendLine($"[+] PFX Serial  : {pfx.SerialNumber}");

                // 2) 우선 SignedCms로 시도 (서명 형태일 가능성 높음)
                if (TryDecodeSignedCms(blob, out var signedCms, sb))
                {
                    // 서명 무결성(체인 제외) 확인
                    try
                    {
                        signedCms.CheckSignature(true);
                        sb.AppendLine("[+] SignedCms: 서명 무결성 OK");
                    }
                    catch (Exception ex)
                    {
                        sb.AppendLine($"[!] SignedCms: 서명 무결성 실패 - {ex.Message}");
                    }

                    // 2-1) 서명에 원문(Attached)이 들어있다면 우선 그것을 content로
                    var content = signedCms.ContentInfo.Content;
                    if (content != null && content.Length > 0)
                    {
                        sb.AppendLine("[+] SignedCms: 원문 포함(Attached) 탐지");

                        // 2-2) 그 원문이 추가로 EnvelopedCms(암호문)인지 시도
                        if (TryDecodeAndDecryptEnvelopedCms(content, pfx, out var decrypted, sb))
                        {
                            sb.AppendLine("[+] Attached 컨텐츠가 EnvelopedCms였고 복호화 성공");
                            info = sb.ToString();
                            return decrypted;
                        }
                        else
                        {
                            // 그냥 평문일 가능성 (혹은 암호문이나 열 수 없음)
                            sb.AppendLine("[i] Attached 컨텐츠를 EnvelopedCms로 복호화하지 못했음 → 그대로 반환");
                            info = sb.ToString();
                            return content;
                        }
                    }
                    else
                    {
                        // Detached 서명일 가능성: 원문이 없음
                        sb.AppendLine("[i] SignedCms: 원문 미포함(Detached 서명) → 원문 필요");
                        info = sb.ToString();
                        return null;
                    }
                }

                // 3) SignedCms가 아니면 바로 EnvelopedCms(암호화)로 시도
                if (TryDecodeAndDecryptEnvelopedCms(blob, pfx, out var plaintext, sb))
                {
                    sb.AppendLine("[+] Top-level EnvelopedCms 복호화 성공");
                    info = sb.ToString();
                    return plaintext;
                }

                // 4) 둘 다 아니면 실패
                sb.AppendLine("[x] 입력이 SignedCms도 EnvelopedCms도 아니거나, 해석/복호화 실패");
                info = sb.ToString();
                return null;
            }
            catch (Exception ex)
            {
                sb.AppendLine("[x] 오류: " + ex);
                info = sb.ToString();
                return null;
            }
        }


        //  Cms 문자열을 분석한다.
        public static string AnalyzeCmsData(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("입력 문자열이 비어 있습니다.", nameof(input));

            var sb = new StringBuilder();

            // 1) 입력 정리
            string clean = input.Trim().Replace(" ", "").Replace("\r", "").Replace("\n", "");

            byte[] derBytes;

            // 2) HEX 또는 Base64 판별 후 바이트 변환
            if (Regex.IsMatch(clean, @"\A[0-9A-Fa-f]+\z") && clean.Length % 2 == 0)
            {
                // HEX
                derBytes = Enumerable.Range(0, clean.Length / 2)
                                     .Select(i => Convert.ToByte(clean.Substring(i * 2, 2), 16))
                                     .ToArray();
            }
            else
            {
                try
                {
                    // Base64
                    derBytes = Convert.FromBase64String(clean);
                }
                catch
                {
                    throw new ArgumentException("입력 문자열이 HEX도 아니고 Base64도 아닙니다.");
                }
            }

            if (derBytes.Length == 0)
                throw new ArgumentException("디코딩된 바이트 길이가 0입니다.");

            // 3) CMS 구조 검사 (SignedData OID 포함 여부)
            if (!LooksLikeCmsSignedData(derBytes))
                throw new ArgumentException("입력은 CMS SignedData 구조로 보이지 않습니다.");

            // 4) 파싱 시도 (우선 Parser, 실패 시 CmsSignedData fallback)
            CmsSignedData signedData;
            try
            {
                signedData = new CmsSignedData(derBytes);
            }
            catch
            {
                // ContentInfo 래핑 없는 경우 fallback
                var asn1Obj = Asn1Object.FromByteArray(derBytes);
                var seq = Asn1Sequence.GetInstance(asn1Obj);
                var ci = Org.BouncyCastle.Asn1.Cms.ContentInfo.GetInstance(seq);

                if (ci.Content is Asn1OctetString octs)
                    signedData = new CmsSignedData(octs.GetOctets());
                else
                    signedData = new CmsSignedData(ci);
            }

            // 5) 인증서 출력
            IX509Store certStore = signedData.GetCertificates("Collection");
            var certs = certStore.GetMatches(null);
            sb.AppendLine("== Certificates ==");
            foreach (object obj in certs)
            {
                if (obj is Org.BouncyCastle.X509.X509Certificate cert)
                {
                    sb.AppendLine($"Subject: {cert.SubjectDN}");
                    sb.AppendLine($"Issuer:  {cert.IssuerDN}");
                    sb.AppendLine($"Serial:  {cert.SerialNumber}");
                    sb.AppendLine();
                }
            }

            // 6) SignerInfos 출력
            SignerInformationStore signerStore = signedData.GetSignerInfos();
            ICollection signers = signerStore.GetSigners();
            sb.AppendLine("== SignerInfos ==");
            foreach (SignerInformation signer in signers)
            {
                var sid = signer.SignerID;
                sb.AppendLine($"Signer Serial: {sid.SerialNumber}");
                sb.AppendLine($"Signer Issuer: {sid.Issuer}");
                sb.AppendLine();

                var signedAttrs = signer.SignedAttributes;
                if (signedAttrs != null)
                {
                    foreach (Asn1Encodable ae in signedAttrs.ToAsn1EncodableVector())
                    {
                        var attr = Org.BouncyCastle.Asn1.Cms.Attribute.GetInstance(ae);
                        sb.AppendLine($"  OID:    {attr.AttrType.Id}");
                        sb.AppendLine($"  Values: {attr.AttrValues}");
                        sb.AppendLine();
                    }
                }

                byte[] sigBytes = signer.GetSignature();
                string sigHex = BitConverter.ToString(sigBytes).Replace("-", "");
                sb.AppendLine("Signature (HEX):");
                sb.AppendLine(sigHex);
                sb.AppendLine();
            }

            // 7) 서명된 콘텐츠 (attached 서명일 경우만)
            if (signedData.SignedContent != null)
            {
                var contentObj = signedData.SignedContent.GetContent();
                if (contentObj is byte[] contentBytes)
                {
                    string original = Encoding.UTF8.GetString(contentBytes);
                    sb.AppendLine("== Signed Content ==");
                    sb.AppendLine(original);
                }
                else
                {
                    sb.AppendLine("== Signed Content is not a byte[]; type: " + contentObj.GetType());
                }
            }
            else
            {
                sb.AppendLine("서명된 콘텐츠(eContent)가 포함되어 있지 않습니다. Detached 서명입니다.");
            }

            return sb.ToString();
        }

        // ===== Helpers =====

        private static byte[] LoadBytesSmart(string input)
        {
            if (File.Exists(input))
                return File.ReadAllBytes(input);

            string s = input.Trim();

            // PEM 제거
            if (s.Contains("-----BEGIN"))
            {
                var sb = new StringBuilder();
                foreach (var line in s.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (line.StartsWith("-----")) continue;
                    sb.Append(line.Trim());
                }
                return Convert.FromBase64String(sb.ToString());
            }

            // Base64로 가정
            return Convert.FromBase64String(s);
        }

        private static bool TryDecodeSignedCms(byte[] data, out SignedCms cms, StringBuilder log)
        {
            cms = null;
            try
            {
                cms = new SignedCms();
                cms.Decode(data);
                log.AppendLine("[+] SignedCms 디코드 성공");
                log.AppendLine($"    - Certificates: {cms.Certificates.Count}, Signers: {cms.SignerInfos.Count}");
                return true;
            }
            catch (Exception ex)
            {
                log.AppendLine($"[i] SignedCms 디코드 아님/실패: {ex.Message}");
                return false;
            }
        }

        private static bool TryDecodeAndDecryptEnvelopedCms(byte[] data, X509Certificate2 pfx, out byte[] plaintext, StringBuilder log)
        {
            plaintext = null;
            try
            {
                var env = new EnvelopedCms();
                env.Decode(data);
                log.AppendLine("[+] EnvelopedCms 디코드 성공");
                try
                {
                    // 수신자 키로 복호화 시도
                    env.Decrypt(new X509Certificate2Collection(pfx));
                    plaintext = env.ContentInfo.Content;
                    log.AppendLine("[+] EnvelopedCms 복호화 성공");
                    return true;
                }
                catch (Exception ex2)
                {
                    log.AppendLine($"[!] EnvelopedCms 복호화 실패: {ex2.Message}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                log.AppendLine($"[i] EnvelopedCms 디코드 아님/실패: {ex.Message}");
                return false;
            }
        }

        // --- 유틸 함수 ---
        static readonly byte[] OID_SIGNEDDATA_ENC =
        { 0x06,0x09, 0x2A,0x86,0x48,0x86,0xF7,0x0D,0x01,0x07,0x02 };

        static bool LooksLikeCmsSignedData(byte[] data)
        {
            if (data == null || data.Length < 4) return false;
            if (data[0] != 0x30) return false; // DER SEQUENCE 시작

            // 앞부분에서 SignedData OID 바이트 패턴 존재 여부 검사 (~최대 2KB)
            for (int i = 0; i < Math.Min(data.Length - OID_SIGNEDDATA_ENC.Length, 2048); i++)
            {
                bool ok = true;
                for (int j = 0; j < OID_SIGNEDDATA_ENC.Length; j++)
                {
                    if (data[i + j] != OID_SIGNEDDATA_ENC[j]) { ok = false; break; }
                }
                if (ok) return true;
            }
            return false;
        }

        //  pfx의 모든 oid와 속성, number 들을 추출한다. -> 컨테이너 안에 VID attribute가 있느냐/없느냐 확인
        public static void DumpAllPfxAttributes(string pfxPath, string password)
        {
            byte[] pfxBytes = File.ReadAllBytes(pfxPath);
            var store = new Pkcs12Store(new MemoryStream(pfxBytes), (password ?? "").ToCharArray());

            Console.WriteLine("=== [KeyEntry BagAttributes] ===");
            foreach (string alias in store.Aliases)
            {
                if (!store.IsKeyEntry(alias)) continue;
                var key = store.GetKey(alias);
                foreach (var k in key.BagAttributeKeys)
                {
                    var oid = (k is string s) ? new DerObjectIdentifier(s) : (DerObjectIdentifier)k;
                    var v = key.GetBagAttribute(oid);
                    PrintAttr(alias, "KeyBag", oid, v);
                }
            }

            Console.WriteLine("=== [CertEntry BagAttributes] ===");
            foreach (string alias in store.Aliases)
            {
                var ce = store.GetCertificate(alias);
                if (ce == null) continue;
                foreach (var k in ce.BagAttributeKeys)
                {
                    var oid = (k is string s) ? new DerObjectIdentifier(s) : (DerObjectIdentifier)k;
                    var v = ce.GetBagAttribute(oid);
                    PrintAttr(alias, "CertBag", oid, v);
                }
            }

            // PKCS#8 Attributes (ShroudedKeyBag 복호화)
            Console.WriteLine("=== [PKCS#8 PrivateKeyInfo.Attributes] ===");
            var pfx = Pfx.GetInstance(Asn1Object.FromByteArray(pfxBytes));
            var authSafeOctets = Asn1OctetString.GetInstance(pfx.AuthSafe.Content).GetOctets();
            var authSafe = AuthenticatedSafe.GetInstance(Asn1Object.FromByteArray(authSafeOctets));
            foreach (var ci in authSafe.GetContentInfo())
            {
                if (!ci.ContentType.Equals(PkcsObjectIdentifiers.Data)) continue;
                var scSeq = Asn1Sequence.GetInstance(Asn1OctetString.GetInstance(ci.Content).GetOctets());
                foreach (Asn1Encodable e in scSeq)
                {
                    var bag = SafeBag.GetInstance(e);
                    if (!bag.BagID.Equals(PkcsObjectIdentifiers.Pkcs8ShroudedKeyBag)) continue;

                    var encInfo = EncryptedPrivateKeyInfo.GetInstance(bag.BagValue);
                    var keyParam = PrivateKeyFactory.DecryptKey((password ?? "").ToCharArray(), encInfo);
                    var pki = PrivateKeyInfoFactory.CreatePrivateKeyInfo(keyParam);

                    var attrs = pki.Attributes; // Asn1Set
                    if (attrs == null) continue;

                    for (int i = 0; i < attrs.Count; i++)
                    {
                        var seq = Asn1Sequence.GetInstance(attrs[i]);
                        var typeOid = DerObjectIdentifier.GetInstance(seq[0]);
                        var values = Asn1Set.GetInstance(seq[1]);
                        Console.WriteLine($"[PKCS8] OID={typeOid.Id}, count={values.Count}");
                        for (int j = 0; j < values.Count; j++)
                        {
                            var obj = values[j].ToAsn1Object();
                            byte[] raw = obj is Asn1OctetString os ? os.GetOctets() : obj.GetEncoded();
                            Console.WriteLine($"       -> len={raw.Length}, b64={Convert.ToBase64String(raw)}");
                        }
                    }
                }
            }
        }

        static void PrintAttr(string alias, string where, DerObjectIdentifier oid, object val)
        {
            byte[] raw = null;
            if (val is Asn1OctetString os) raw = os.GetOctets();
            else if (val is Asn1Encodable ae) raw = ae.ToAsn1Object().GetEncoded();

            var b64 = raw != null ? Convert.ToBase64String(raw) : "(non-bytes)";
            var len = raw != null ? raw.Length : -1;
            Console.WriteLine($"[{where}] alias={alias}, OID={oid.Id}, len={len}, b64={b64}");
        }

        private static bool LooksLikePem(byte[] data)
        {
            var s = Encoding.ASCII.GetString(data);
            return s.Contains("-----BEGIN ");
        }
        private static byte[] PemToDer(string pem)
        {
            // BEGIN/END 라인 제거 + 공백 제거 후 Base64 디코딩
            string[] markers = {
            "-----BEGIN ENCRYPTED PRIVATE KEY-----",
            "-----END ENCRYPTED PRIVATE KEY-----",
            "-----BEGIN PRIVATE KEY-----",
            "-----END PRIVATE KEY-----"
        };
            foreach (var m in markers) pem = pem.Replace(m, "");
            pem = pem.Replace("\r", "").Replace("\n", "").Replace(" ", "");
            return Convert.FromBase64String(pem);
        }
        

        public static bool IsHex(string input)
        {
            return input.Length % 2 == 0 && Regex.IsMatch(input, @"\A[0-9a-fA-F]+\z");
        }

        public static bool IsBase64(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            if (input.Length % 4 != 0) return false;

            // A–Z, a–z, 0–9, +, /, = 만 허용
            if (!Regex.IsMatch(input, @"^[A-Za-z0-9+/]*={0,2}$"))
                return false;

            try
            {
                // 실제 디코딩까지 시도 (성공해야만 진짜 Base64)
                Convert.FromBase64String(input);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsDer(byte[] data)
        {
            if (data == null || data.Length < 2)
                return false;

            // DER 구조체는 보통 SEQUENCE(0x30)로 시작
            if (data[0] != 0x30)
                return false;

            int lengthByte = data[1];
            if (lengthByte < 0x80)
            {
                // short form length
                return data.Length >= 2 + lengthByte;
            }
            else
            {
                // long form length
                int lenLen = lengthByte & 0x7F;
                if (lenLen == 0 || lenLen > 4) return false;

                if (data.Length < 2 + lenLen) return false;

                int contentLen = 0;
                for (int i = 0; i < lenLen; i++)
                    contentLen = (contentLen << 8) | data[2 + i];

                return data.Length >= 2 + lenLen + contentLen;
            }
        }

        // string 입력 오버로드 (HEX 또는 Base64 자동 처리)
        public static bool IsDer(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string clean = input.Trim().Replace(" ", "").Replace("\r", "").Replace("\n", "");

            byte[] data;
            try
            {
                // HEX인지 확인
                if (Regex.IsMatch(clean, @"\A[0-9A-Fa-f]+\z") && clean.Length % 2 == 0)
                {
                    data = Enumerable.Range(0, clean.Length / 2)
                                     .Select(i => Convert.ToByte(clean.Substring(i * 2, 2), 16))
                                     .ToArray();
                }
                else
                {
                    // HEX 아니면 Base64 시도
                    data = Convert.FromBase64String(clean);
                }
            }
            catch
            {
                return false;
            }

            return IsDer(data);
        }
    }
}

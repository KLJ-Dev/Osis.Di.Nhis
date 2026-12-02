using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using Org.BouncyCastle.Crypto.Paddings;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Engines;
using System.Collections.Generic;

namespace Osis.DI.Tools.Sign
{
    public class SignTool
    {
        static readonly DerObjectIdentifier OID_VID =
       new DerObjectIdentifier("1.2.410.200004.10.1.1.3");

        /*-----Key 관련 로직-----*/

        //  내부 로직에서 이용할 publickey를 불러온다.
        private static AsymmetricKeyParameter GetPublicKey(string certPath)
        {
            Org.BouncyCastle.X509.X509Certificate cert;
            try
            {
                byte[] certBytes = File.ReadAllBytes(certPath);
                var parser = new X509CertificateParser();
                // parser.ReadCertificate 은 byte[] 또는 Stream 둘 다 지원합니다
                cert = parser.ReadCertificate(certBytes);
            }
            catch
            {
                throw;
            }

            return cert.GetPublicKey();
        }

        //  내부 로직에서 이용할 privatekey를 불러온다.
        // OID → Cipher 이름 매핑
        private static string ResolveCipherName(DerObjectIdentifier oid)
        {
            var id = oid.Id;

            // KISA SEED CBC
            if (id == "1.2.410.200004.1.4") return "SEED/CBC/PKCS7Padding";

            // 3DES CBC
            if (id == "1.2.840.113549.3.7") return "DESede/CBC/PKCS7Padding";

            // AES CBC (128/192/256)
            if (id == "2.16.840.1.101.3.4.1.2"   // aes128-CBC
             || id == "2.16.840.1.101.3.4.1.22" // aes192-CBC
             || id == "2.16.840.1.101.3.4.1.42" // aes256-CBC
            ) return "AES/CBC/PKCS7Padding";

            // 알 수 없는 경우엔 그대로 시도(대개 실패하므로, 호출부에서 예외 처리)
            return id;
        }

        // OID → 키 사이즈(비트)
        private static int ResolveKeySizeBits(DerObjectIdentifier oid)
        {
            var id = oid.Id;

            if (id == "2.16.840.1.101.3.4.1.2") return 128; // AES-128-CBC
            if (id == "2.16.840.1.101.3.4.1.22") return 192; // AES-192-CBC
            if (id == "2.16.840.1.101.3.4.1.42") return 256; // AES-256-CBC
            if (id == "1.2.840.113549.3.7") return 192; // DESede CBC (24 bytes)
            if (id == "1.2.410.200004.1.4") return 128; // SEED CBC (16 bytes)

            // 기본값(가급적 명시 OID만 통과되도록 위에서 모두 처리)
            return 256;
        }

        public static AsymmetricKeyParameter GetPrivateKey(string keyFilePath, string password)
        {
            try
            {
                byte[] plain;

                // --- 파일 로드 ---
                byte[] encoded = File.ReadAllBytes(keyFilePath);

                // --- EncryptedPrivateKeyInfo 파싱 ---
                Asn1Sequence seq;
                using (var ain = new Asn1InputStream(encoded))
                    seq = (Asn1Sequence)ain.ReadObject();

                var encInfo = EncryptedPrivateKeyInfo.GetInstance(seq);
                var algId = encInfo.EncryptionAlgorithm;
                var cipherTxt = encInfo.GetEncryptedData();

                // --- PBES2 (RFC 8018) ---
                if (algId.Algorithm.Equals(PkcsObjectIdentifiers.IdPbeS2))
                {
                    var p2params = (Asn1Sequence)algId.Parameters;
                    var kdfAlgId = AlgorithmIdentifier.GetInstance(p2params[0]);
                    var kdfParams = Pbkdf2Params.GetInstance(kdfAlgId.Parameters);
                    byte[] salt = kdfParams.GetSalt();
                    int iter = kdfParams.IterationCount.IntValue;

                    var encSchemeAlgId = AlgorithmIdentifier.GetInstance(p2params[1]);
                    // CBC의 경우 일반적으로 OCTET STRING IV
                    byte[] ivPbes2 = Asn1OctetString.GetInstance(encSchemeAlgId.Parameters).GetOctets();

                    // PBKDF2: UTF-8로 파스워드 바이트 생성
                    var gen = new Pkcs5S2ParametersGenerator();
                    gen.Init(
                        PbeParametersGenerator.Pkcs5PasswordToUtf8Bytes(password.ToCharArray()),
                        salt,
                        iter
                    );

                    int keyBits = ResolveKeySizeBits(encSchemeAlgId.Algorithm);
                    var keyParam = (KeyParameter)gen.GenerateDerivedParameters(keyBits);

                    string cipherName = ResolveCipherName(encSchemeAlgId.Algorithm);
                    var cipher = CipherUtilities.GetCipher(cipherName);
                    cipher.Init(false, new ParametersWithIV(keyParam, ivPbes2));
                    plain = cipher.DoFinal(cipherTxt);
                }
                // --- seedCBCWithSHA1 (1.2.410.200004.1.15) ---
                else if (algId.Algorithm.Equals(new DerObjectIdentifier("1.2.410.200004.1.15")))
                {
                    var p = (Asn1Sequence)algId.Parameters;
                    byte[] salt = Asn1OctetString.GetInstance(p[0]).GetOctets();
                    int iter = ((DerInteger)p[1]).Value.IntValue;

                    // 1) SHA-1 반복
                    IDigest sha1 = new Sha1Digest();
                    byte[] dk = new byte[sha1.GetDigestSize()];
                    sha1.BlockUpdate(System.Text.Encoding.ASCII.GetBytes(password), 0, password.Length);
                    sha1.BlockUpdate(salt, 0, salt.Length);
                    sha1.DoFinal(dk, 0);
                    for (int i = 1; i < iter; i++)
                    {
                        sha1.Reset();
                        sha1.BlockUpdate(dk, 0, dk.Length);
                        sha1.DoFinal(dk, 0);
                    }

                    // 2) 키/IV 파생
                    byte[] keyData = new byte[16];
                    byte[] digestPart = new byte[4];
                    Array.Copy(dk, 0, keyData, 0, 16);
                    Array.Copy(dk, 16, digestPart, 0, 4);

                    sha1.Reset();
                    sha1.BlockUpdate(digestPart, 0, digestPart.Length);
                    byte[] fullDigest = new byte[sha1.GetDigestSize()]; // 20 bytes
                    sha1.DoFinal(fullDigest, 0);

                    byte[] iv = new byte[16];
                    Array.Copy(fullDigest, 0, iv, 0, 16);

                    // seedCBC(OID 1.2.410.200004.1.4) → 고정 IV (16바이트) 사용 케이스 보정
                    if (algId.Algorithm.Equals(new DerObjectIdentifier("1.2.410.200004.1.4")))
                        iv = System.Text.Encoding.ASCII.GetBytes("0123456789012345"); // 16 bytes

                    var cipher = CipherUtilities.GetCipher("SEED/CBC/PKCS7Padding");
                    cipher.Init(false, new ParametersWithIV(new KeyParameter(keyData), iv));
                    plain = cipher.DoFinal(cipherTxt);
                }
                else
                {
                    throw new NotSupportedException("지원되지 않는 암호화 스킴: " + algId.Algorithm.Id);
                }

                // --- PKCS#8 복원 ---
                var pkInfo = PrivateKeyInfo.GetInstance(Asn1Object.FromByteArray(plain));
                return PrivateKeyFactory.CreateKey(pkInfo);
            }
            catch
            {
                throw;
            }
        }

        private static AsymmetricKeyParameter GetPrivateKey(string keyFilePath, string password, out PrivateKeyInfo pkInfo)
        {
            pkInfo = null;
            byte[] plain;

            byte[] encoded = File.ReadAllBytes(keyFilePath);

            // PEM을 받았을 수도 있으니 간단히 처리 (선택)
            if (encoded.Length > 0 && encoded[0] != 0x30) // DER의 첫 바이트(SEQ=0x30)가 아니면 PEM일 가능성
            {
                string txt = File.ReadAllText(keyFilePath).Trim();
                if (txt.StartsWith("-----BEGIN"))
                {
                    string b64 = txt.Replace("-----BEGIN ENCRYPTED PRIVATE KEY-----", "")
                                    .Replace("-----END ENCRYPTED PRIVATE KEY-----", "")
                                    .Replace("-----BEGIN PRIVATE KEY-----", "")
                                    .Replace("-----END PRIVATE KEY-----", "")
                                    .Replace("\r", "").Replace("\n", "").Trim();
                    encoded = Convert.FromBase64String(b64);
                }
            }

            // 1) EncryptedPrivateKeyInfo or Plain PKCS#8
            Asn1Sequence seq;
            using (var ain = new Asn1InputStream(encoded))
                seq = (Asn1Sequence)ain.ReadObject();

            var maybeEnc = EncryptedPrivateKeyInfo.GetInstance(seq);
            var algId = maybeEnc.EncryptionAlgorithm;

            if (algId != null)
            {
                // 암호화된 PKCS#8
                var cipherText = maybeEnc.GetEncryptedData();

                if (algId.Algorithm.Equals(PkcsObjectIdentifiers.IdPbeS2))
                {
                    // --- PBES2 ---
                    var p2params = (Asn1Sequence)algId.Parameters;
                    var kdfAlgId = AlgorithmIdentifier.GetInstance(p2params[0]);
                    var kdfParams = Pbkdf2Params.GetInstance(kdfAlgId.Parameters);
                    byte[] salt = kdfParams.GetSalt();
                    int iter = kdfParams.IterationCount.IntValue;

                    var encSchemeAlgId = AlgorithmIdentifier.GetInstance(p2params[1]);
                    byte[] ivPbes2 = Asn1OctetString.GetInstance(encSchemeAlgId.Parameters).GetOctets();

                    var gen = new Pkcs5S2ParametersGenerator();
                    gen.Init(PbeParametersGenerator.Pkcs5PasswordToBytes((password ?? "").ToCharArray()), salt, iter);
                    var keyParam = (KeyParameter)gen.GenerateDerivedParameters(256);

                    var cipher = CipherUtilities.GetCipher(encSchemeAlgId.Algorithm.Id + "/CBC/PKCS7Padding");
                    cipher.Init(false, new ParametersWithIV(keyParam, ivPbes2));
                    plain = cipher.DoFinal(cipherText);
                }
                else if (algId.Algorithm.Equals(new DerObjectIdentifier("1.2.410.200004.1.15")) // seedCBCWithSHA1
                      || algId.Algorithm.Equals(new DerObjectIdentifier("1.2.410.200004.1.4")))   // (특수 케이스)
                {
                    // --- KISA SEED CBC with SHA1 ---
                    var p = (Asn1Sequence)algId.Parameters;
                    byte[] salt = Asn1OctetString.GetInstance(p[0]).GetOctets();
                    int iter = ((DerInteger)p[1]).Value.IntValue;

                    IDigest sha1 = new Sha1Digest();
                    byte[] dk = new byte[sha1.GetDigestSize()]; // 20 bytes
                    byte[] pw = Encoding.ASCII.GetBytes(password ?? "");
                    sha1.BlockUpdate(pw, 0, pw.Length);
                    sha1.BlockUpdate(salt, 0, salt.Length);
                    sha1.DoFinal(dk, 0);
                    for (int i = 1; i < iter; i++)
                    {
                        sha1.Reset();
                        sha1.BlockUpdate(dk, 0, dk.Length);
                        sha1.DoFinal(dk, 0);
                    }

                    byte[] keyData = new byte[16];
                    byte[] digestPart = new byte[4];
                    Array.Copy(dk, 0, keyData, 0, 16);
                    Array.Copy(dk, 16, digestPart, 0, 4);

                    sha1.Reset();
                    sha1.BlockUpdate(digestPart, 0, digestPart.Length);
                    byte[] fullDigest = new byte[sha1.GetDigestSize()];
                    sha1.DoFinal(fullDigest, 0);

                    byte[] iv = new byte[16];
                    Array.Copy(fullDigest, 0, iv, 0, 16);

                    // 주의: 고정 IV 문자열은 16바이트여야 함 ("0123456789012345")
                    if (algId.Algorithm.Equals(new DerObjectIdentifier("1.2.410.200004.1.4")))
                        iv = Encoding.ASCII.GetBytes("0123456789012345");

                    var cipher = CipherUtilities.GetCipher("SEED/CBC/PKCS7Padding");
                    cipher.Init(false, new ParametersWithIV(new KeyParameter(keyData), iv));
                    plain = cipher.DoFinal(cipherText);
                }
                else
                {
                    throw new NotSupportedException("지원되지 않는 암호화 스킴: " + algId.Algorithm);
                }

                // 복호화된 **원본** PKCS#8
                pkInfo = PrivateKeyInfo.GetInstance(Asn1Object.FromByteArray(plain));
                return PrivateKeyFactory.CreateKey(pkInfo);
            }
            else
            {
                // 평문 PKCS#8
                pkInfo = PrivateKeyInfo.GetInstance(Asn1Object.FromByteArray(encoded));
                return PrivateKeyFactory.CreateKey(pkInfo);
            }
        }

        public static string FindKeyFile(string directoryOrFilePath, string password)
        {
            string extension = ".key";
            string result = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(directoryOrFilePath) || string.IsNullOrEmpty(extension))
                    return string.Empty;

                //  주어진 디렉터리의 모든 .key 파일 리스트를 불러온다.
                List<string> lstKeyfile = FindFilesByExtension(directoryOrFilePath, extension);

                string privatekeyPath = string.Empty;

                //  .key 파일이 다수인경우 짝을 찾는다.
                if (lstKeyfile.Count != 1)
                {
                    foreach (string keypath in lstKeyfile)
                    {
                        if (SignTool.IsKeyPairMatch(directoryOrFilePath, keypath, password))
                        {
                            result = keypath;   
                        }
                    }
                }
                else
                {
                    result = lstKeyfile[0];
                }
            }
            catch
            {
                throw;
            }
            return result;
        }

        private static List<string> FindFilesByExtension(string directoryOrFilePath, string extension)
        {
            if (string.IsNullOrEmpty(directoryOrFilePath) || string.IsNullOrEmpty(extension))
                return new List<string>();

            // 확장자 정규화
            string ext = extension.StartsWith(".")
                ? extension.ToLowerInvariant()
                : "." + extension.ToLowerInvariant();

            // 디렉터리 식별
            string dir = Directory.Exists(directoryOrFilePath)
                ? directoryOrFilePath
                : Path.GetDirectoryName(directoryOrFilePath);

            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
                return new List<string>();

            string stem = Directory.Exists(directoryOrFilePath)
                ? null
                : Path.GetFileNameWithoutExtension(directoryOrFilePath);

            var matches = new List<string>();

            // 1) 동일 베이스이름 우선
            if (!string.IsNullOrEmpty(stem))
            {
                string candidate = Path.Combine(dir, stem + ext);
                if (File.Exists(candidate))
                    matches.Add(Path.GetFullPath(candidate));
            }

            // 2) 폴더 내 확장자 일치 전체 수집
            foreach (var file in Directory.GetFiles(dir))
            {
                if (string.Equals(Path.GetExtension(file), ext, StringComparison.OrdinalIgnoreCase))
                {
                    // 동일 베이스이름에서 이미 추가된 것은 제외
                    if (matches.Count == 0 || !string.Equals(file, matches[0], StringComparison.OrdinalIgnoreCase))
                        matches.Add(Path.GetFullPath(file));
                }
            }

            // 동일 베이스이름이 맨 앞, 나머지는 파일명 오름차순
            if (matches.Count > 1)
            {
                var head = matches.Take(1);
                var tail = matches.Skip(1).OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);
                matches = head.Concat(tail).ToList();
            }

            return matches;
        }

        /// <summary>
        /// cert의 certificatePolicies(2.5.29.32) 확장에서 PolicyIdentifier OID(정책 OID)들을 추출한다.
        /// 정책 OID가 없거나 파싱 실패 시 빈 리스트 반환.
        /// </summary>
        public static List<string> GetPolicyOids(X509Certificate2 cert)
        {
            var result = new List<string>();
            if (cert == null) return result;

            // 1) certificatePolicies 확장 찾기 (OID: 2.5.29.32)
            var cpExt = cert.Extensions
                            .Cast<System.Security.Cryptography.X509Certificates.X509Extension>()
                            .FirstOrDefault(e => e.Oid != null && e.Oid.Value == "2.5.29.32");

            if (cpExt == null) return result;

            try
            {
                // 2) 확장 RawData 파싱
                // 일부 환경에서는 RawData가 OCTET STRING 래핑일 수 있으므로 두 단계로 안전 처리
                Asn1Object obj = Asn1Object.FromByteArray(cpExt.RawData);
                Asn1Sequence seq = obj as Asn1Sequence;

                if (seq == null)
                {
                    // OCTET STRING 래핑 → 내부 바이트 재파싱
                    var os = Asn1OctetString.GetInstance(obj);
                    obj = Asn1Object.FromByteArray(os.GetOctets());
                    seq = Asn1Sequence.GetInstance(obj);
                }

                // 3) PolicyInformation SEQUENCE 순회
                foreach (Asn1Encodable enc in seq)
                {
                    var pi = PolicyInformation.GetInstance(enc);
                    if (pi != null && pi.PolicyIdentifier != null)
                        result.Add(pi.PolicyIdentifier.Id); // 예: "1.2.410.200004.5.1.1.5"
                }
            }
            catch
            {
                // 파싱 실패 → 빈 리스트 반환
            }

            return result;
        }

        // 3) 인증서 시리얼 번호 (16진수) 추출
        public static string GetSerialNumber(string certPath, bool hexVersion)
        {
            // 1) BouncyCastle X509CertificateParser로 인증서 로드
            var parser = new X509CertificateParser();
            var cert = parser.ReadCertificate(File.ReadAllBytes(certPath));

            // 2) BouncyCastle.Math.BigInteger 형태의 serial number
            var serial = cert.SerialNumber;

            // 3) hexVersion에 따라 포맷 분기
            if (hexVersion)
            {
                // 16진수, 대문자
                return ConvertHexVersion(serial);
            }
            else
            {
                // 10진수
                return serial.ToString(10);
            }
        }
        public static string GetSerialNumber(string certOrPfxPath, string password, bool hexVersion)
        {
            string ext = (Path.GetExtension(certOrPfxPath) ?? "").ToLowerInvariant();

            Org.BouncyCastle.X509.X509Certificate cert = null;

            if (ext == ".pfx" || ext == ".p12")
            {
                // --- PFX 경로 ---
                using (var fs = File.OpenRead(certOrPfxPath))
                {
                    var store = new Pkcs12Store(fs, (password ?? "").ToCharArray());
                    foreach (string alias in store.Aliases)
                    {
                        if (store.IsKeyEntry(alias) || store.IsCertificateEntry(alias))
                        {
                            var ce = store.GetCertificate(alias);
                            if (ce != null)
                            {
                                cert = ce.Certificate;
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                // --- 일반 DER/CRT ---
                var parser = new X509CertificateParser();
                cert = parser.ReadCertificate(File.ReadAllBytes(certOrPfxPath));
            }

            if (cert == null)
                throw new InvalidOperationException("인증서를 읽지 못했습니다.");

            var serial = cert.SerialNumber;

            return hexVersion
                ? ConvertHexVersion(serial)  // 기존 구현 활용
                : serial.ToString(10);
        }

        //  공개키를 pem 문자열로 만들어준다.
        public static string PublicKeyToPem(string certPath)
        {
            // 1) 인증서 로드
            byte[] certBytes = File.ReadAllBytes(certPath);
            var parser = new X509CertificateParser();
            var cert = parser.ReadCertificate(certBytes);

            // 2) PEM 문자열 생성
            //  우리같은 윈도우 계열은 줄바꿀때 \r\n 들어가고
            //  홈택스 같은 유닉스계열(인듯)은 줄바꿀때 \n 들어간다.
            //  url인코딩같이 다르게 나오기 때문에 유닉스계열에 맞춰 \n으로 통일한다.
            using (var sw = new StringWriter())
            {
                sw.NewLine = "\n"; // 줄바꿈 고정
                var pemWriter = new PemWriter(sw);
                pemWriter.WriteObject(cert);
                pemWriter.Writer.Flush();
                return sw.ToString();
            }
        }

        public static string GetPublicKeyFromPfx(string pfxPath, string pfxPassword)
        {
            if (string.IsNullOrWhiteSpace(pfxPath) || !File.Exists(pfxPath))
                throw new FileNotFoundException("PFX 파일을 찾을 수 없습니다.", pfxPath);

            using (var fs = File.OpenRead(pfxPath))
            {
                var store = new Pkcs12Store(fs, (pfxPassword ?? "").ToCharArray());

                // 첫 번째 키 엔트리 선택
                string alias = null;
                foreach (string a in store.Aliases)
                {
                    if (store.IsKeyEntry(a)) { alias = a; break; }
                }
                if (alias == null)
                    throw new Exception("PFX 내에 개인키 엔트리가 없습니다.");

                var keyEntry = store.GetKey(alias);
                if (keyEntry == null)
                    throw new Exception("개인키 로드 실패");

                var certEntry = store.GetCertificate(alias);
                if (certEntry == null)
                    throw new Exception("인증서 로드 실패");

                AsymmetricKeyParameter privKey = keyEntry.Key;
                Org.BouncyCastle.X509.X509Certificate cert = certEntry.Certificate;

                // PEM 포맷으로 변환
                return ToPem(cert.GetPublicKey());
            }
        }

        public static string GetPrivateKeyFromPfx(string pfxPath, string pfxPassword)
        {
            if (string.IsNullOrWhiteSpace(pfxPath) || !File.Exists(pfxPath))
                throw new FileNotFoundException("PFX 파일을 찾을 수 없습니다.", pfxPath);

            using (var fs = File.OpenRead(pfxPath))
            {
                var store = new Pkcs12Store(fs, (pfxPassword ?? "").ToCharArray());

                // 첫 번째 키 엔트리 선택
                string alias = null;
                foreach (string a in store.Aliases)
                {
                    if (store.IsKeyEntry(a)) { alias = a; break; }
                }
                if (alias == null)
                    throw new Exception("PFX 내에 개인키 엔트리가 없습니다.");

                var keyEntry = store.GetKey(alias);
                if (keyEntry == null)
                    throw new Exception("개인키 로드 실패");

                var certEntry = store.GetCertificate(alias);
                if (certEntry == null)
                    throw new Exception("인증서 로드 실패");

                AsymmetricKeyParameter privKey = keyEntry.Key;
                Org.BouncyCastle.X509.X509Certificate cert = certEntry.Certificate;

                // PEM 포맷으로 변환
                return ToPem(privKey);
            }
        }
        /// <summary>
        /// BouncyCastle 객체를 PEM 문자열로 변환
        /// </summary>
        private static string ToPem(object obj)
        {
            using (var sw = new StringWriter())
            {
                var pw = new Org.BouncyCastle.OpenSsl.PemWriter(sw);
                pw.WriteObject(obj);
                pw.Writer.Flush();
                return sw.ToString();
            }
        }
        public static AsymmetricKeyParameter PemToPublicKey(string certPemString)
        {
            // 문자열을 메모리 스트림으로 변환
            byte[] certBytes;
            using (var sr = new StringReader(certPemString))
            {
                PemReader pemReader = new PemReader(sr);
                var certObj = pemReader.ReadObject();

                if (certObj is Org.BouncyCastle.X509.X509Certificate bcCert)
                {
                    return bcCert.GetPublicKey();
                }
                else if (certObj is Org.BouncyCastle.X509.X509Certificate cert2)
                {
                    return cert2.GetPublicKey();
                }
                else
                {
                    // 혹시 직접 인증서 DER 바이트로 넘어온 경우
                    certBytes = System.Text.Encoding.ASCII.GetBytes(certPemString);
                    Org.BouncyCastle.X509.X509Certificate cert3 = new X509CertificateParser().ReadCertificate(certBytes);
                    return cert3.GetPublicKey();
                }
            }
        }

        //  보통 서명은 개인키와 패스워드로 한다.
        public static byte[] Sign(string keypath, string password, string signmsg)
        {
            try
            {
                AsymmetricKeyParameter key = GetPrivateKey(keypath, password);
                byte[] data = Encoding.UTF8.GetBytes(signmsg);
                return Sign(key, data);
            }
            catch
            {
                throw;
            }
        }

        //  보통 서명은 개인키와 패스워드로 한다.
        private static byte[] Sign(AsymmetricKeyParameter privateKey, string signmsg)
        {
            byte[] data = Encoding.UTF8.GetBytes(signmsg);
            // Signer 생성
            ISigner signer = SignerUtilities.GetSigner("SHA256withRSA");
            signer.Init(true, privateKey);
            signer.BlockUpdate(data, 0, data.Length);
            return signer.GenerateSignature();
        }

        //  보통 서명은 개인키와 패스워드로 한다.
        private static byte[] Sign(AsymmetricKeyParameter privateKey, byte[] data)
        {
            // Signer 생성
            ISigner signer = SignerUtilities.GetSigner("SHA256withRSA");
            signer.Init(true, privateKey);
            signer.BlockUpdate(data, 0, data.Length);
            return signer.GenerateSignature();
        }

        //  pfx 인증서로 서명한다.
        public static byte[] SignWithPfx(string pfxPath, string pw, string signmsg)
        {
            var cert = new X509Certificate2(pfxPath, pw,
                X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);

            // .NET CSP → BouncyCastle key
            var rsaDotNet = (RSACryptoServiceProvider)cert.PrivateKey;
            var bcKey = DotNetUtilities.GetRsaKeyPair(rsaDotNet).Private;

            return Sign(bcKey, signmsg);
        }

        //  개인키로 서명하여 cms 인코딩한다.
        public static byte[] SignDataCms(string certDerPath, string keyPath, string keyPassword, string data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            byte[] dataBytes;
            if (System.Text.RegularExpressions.Regex.IsMatch(data, @"\A[0-9A-Fa-f]+\z") && data.Length % 2 == 0)
                dataBytes = Org.BouncyCastle.Utilities.Encoders.Hex.Decode(data);
            else
                dataBytes = Encoding.UTF8.GetBytes(data);

            return SignDataCms(certDerPath, keyPath, keyPassword, dataBytes, "DER");
        }

        public static byte[] SignDataCms(string certDerPath, string keyPath, string keyPassword, byte[] data, string encoding)
        {
            // 1) 인증서(공개키) 로드
            var bcCert = new X509CertificateParser()
                .ReadCertificate(File.ReadAllBytes(certDerPath));

            // 2) 개인키 로드
            AsymmetricKeyParameter privKey = GetPrivateKey(keyPath, keyPassword);

            // 3) 서명 속성 (서명시간 등)
            var attrTable = new Hashtable
            {
                { Org.BouncyCastle.Asn1.Cms.CmsAttributes.SigningTime,
                  new Org.BouncyCastle.Asn1.Cms.Attribute(
                      Org.BouncyCastle.Asn1.Cms.CmsAttributes.SigningTime,
                      new DerSet(new DerUtcTime(DateTime.UtcNow)))
                }
            };
            var signedAttrs = new Org.BouncyCastle.Asn1.Cms.AttributeTable(attrTable);

            // 4) 서명 알고리즘
            var sigAlg = ResolveSignatureAlgorithm(privKey); // 예: "SHA256withRSA"
            var sigFactory = new Asn1SignatureFactory(sigAlg, privKey);

            var signerInfoBuilder = new SignerInfoGeneratorBuilder();
            signerInfoBuilder.WithSignedAttributeGenerator(
                new DefaultSignedAttributeTableGenerator(signedAttrs));

            var signerInfo = signerInfoBuilder.Build(sigFactory, bcCert);

            // 5) SignedData 생성
            var gen = new CmsSignedDataGenerator();
            gen.AddSignerInfoGenerator(signerInfo);

            // 인증서 포함
            var certStore = X509StoreFactory.Create(
                "CERTIFICATE/COLLECTION",
                new X509CollectionStoreParameters(new System.Collections.ArrayList { bcCert }));
            gen.AddCertificates(certStore);

            // 6) 서명 생성
            var cmsData = new CmsProcessableByteArray(data);
            var signed = gen.Generate(cmsData, encapsulate: true);

            return signed.GetEncoded(encoding);
        }

        //  pfx 인증서로 서명하여 cms 인코딩한다.
        public static byte[] SignDataCmsWithPfx(string pfxPath, string pfxPassword, string data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            byte[] dataBytes;

            // data가 HEX 문자열인지 확인
            if (System.Text.RegularExpressions.Regex.IsMatch(data, @"\A[0-9A-Fa-f]+\z") && data.Length % 2 == 0)
            {
                // HEX → byte[]
                dataBytes = Org.BouncyCastle.Utilities.Encoders.Hex.Decode(data);
            }
            else
            {
                // UTF-8 → byte[]
                dataBytes = Encoding.UTF8.GetBytes(data);
            }

            return SignDataCmsWithPfx(pfxPath, pfxPassword, dataBytes, "DER");
        }

        public static byte[] SignDataCmsWithPfx_comwel(string pfxPath, string pfxPassword, string data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            byte[] dataBytes;

            // data가 HEX 문자열인지 확인
            if (System.Text.RegularExpressions.Regex.IsMatch(data, @"\A[0-9A-Fa-f]+\z") && data.Length % 2 == 0)
            {
                // HEX → byte[]
                dataBytes = Org.BouncyCastle.Utilities.Encoders.Hex.Decode(data);
            }
            else
            {
                // UTF-8 → byte[]
                dataBytes = Encoding.UTF8.GetBytes(data);
            }

            return SignDataCmsWithPfx_comwel(pfxPath, pfxPassword, dataBytes);
        }

        public static byte[] SignDataCmsWithPfx(string pfxPath, string pfxPassword, byte[] data, string encoding)
        {
            // 1) PFX 로드 → cert + privKey
            Pkcs12Store store;
            using (var fs = File.OpenRead(pfxPath))
            {
                store = new Pkcs12Store(fs, (pfxPassword ?? "").ToCharArray());
            }

            string alias = null;
            foreach (string a in store.Aliases)
                if (store.IsKeyEntry(a)) { alias = a; break; }
            if (alias == null) throw new Exception("PFX에서 키 엔트리를 찾지 못했습니다.");

            AsymmetricKeyEntry keyEntry = store.GetKey(alias);
            if (keyEntry == null) throw new Exception("PFX에서 개인키 로드 실패");

            X509CertificateEntry certEntry = store.GetCertificate(alias);
            if (certEntry == null) throw new Exception("PFX에서 인증서 로드 실패");

            AsymmetricKeyParameter privKey = keyEntry.Key;
            var bcCert = certEntry.Certificate;

            // 2) SignedData 생성기
            var gen = new CmsSignedDataGenerator();

            // 서명시간 속성 추가
            var attrTable = new Hashtable
            {
                { Org.BouncyCastle.Asn1.Cms.CmsAttributes.SigningTime,
                  new Org.BouncyCastle.Asn1.Cms.Attribute(
                      Org.BouncyCastle.Asn1.Cms.CmsAttributes.SigningTime,
                      new DerSet(new DerUtcTime(DateTime.UtcNow)))
                }
            };
            var signedAttrs = new Org.BouncyCastle.Asn1.Cms.AttributeTable(attrTable);

            var sigAlg = ResolveSignatureAlgorithm(privKey); // "SHA256withRSA" 등
            var sigFactory = new Asn1SignatureFactory(sigAlg, privKey);

            var signerInfoBuilder = new SignerInfoGeneratorBuilder();
            signerInfoBuilder.WithSignedAttributeGenerator(
                new DefaultSignedAttributeTableGenerator(signedAttrs));

            var signerInfo = signerInfoBuilder.Build(sigFactory, bcCert);
            gen.AddSignerInfoGenerator(signerInfo);

            // 인증서(서명자) 포함
            var certStore = X509StoreFactory.Create(
                "CERTIFICATE/COLLECTION",
                new X509CollectionStoreParameters(new System.Collections.ArrayList { bcCert }));
            gen.AddCertificates(certStore);

            // 3) 원문 포함(encapsulated)으로 signed-data 생성
            var cmsData = new CmsProcessableByteArray(data);
            var signed = gen.Generate(cmsData, encapsulate: true);

            // 4) DER 인코딩으로 리턴 -> BER, DER 인코딩에 따라 값이 달라진다. 공단이나 여러곳 인코딩 값 맞춰볼것
            return signed.GetEncoded(encoding);
        }
        
        public static byte[] SignDataCmsWithPfx_comwel(string pfxPath, string pfxPassword, byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            // 1) PFX 로드
            Pkcs12Store store;
            using (var fs = File.OpenRead(pfxPath))
                store = new Pkcs12Store(fs, (pfxPassword ?? "").ToCharArray());

            string alias = null;
            foreach (string a in store.Aliases)
                if (store.IsKeyEntry(a)) { alias = a; break; }
            if (alias == null) throw new Exception("PFX에서 키 엔트리를 찾지 못했습니다.");

            AsymmetricKeyEntry keyEntry = store.GetKey(alias);
            X509CertificateEntry certEntry = store.GetCertificate(alias);
            var privKey = keyEntry.Key;
            var bcCert = certEntry.Certificate;

            // 2) SignedData 생성기
            var gen = new CmsSignedDataGenerator();

            // SHA1withRSA
            var sigFactory = new Asn1SignatureFactory("SHA1withRSA", privKey);

            // 기본 SignedAttributes(content-type, message-digest 포함)
            var signerInfoBuilder = new SignerInfoGeneratorBuilder();
            var signerInfo = signerInfoBuilder.Build(sigFactory, bcCert);
            gen.AddSignerInfoGenerator(signerInfo);

            // 인증서 포함
            var certs = new System.Collections.ArrayList { bcCert };
            var certStore = X509StoreFactory.Create(
                "CERTIFICATE/COLLECTION",
                new X509CollectionStoreParameters(certs));
            gen.AddCertificates(certStore);

            // 3) Encapsulated CMS (원문 포함)
            var cmsData = new CmsProcessableByteArray(data);
            var signed = gen.Generate(cmsData, encapsulate: true);

            // 4) DER 인코딩
            return signed.GetEncoded("DER");
        }

        //  signedAttrs 없는 버전 -> Comwel
        public static byte[] SignDataCms_NoAttrs(string certDerPath, string keyPath, string keyPassword, string data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            byte[] dataBytes;
            if (System.Text.RegularExpressions.Regex.IsMatch(data, @"\A[0-9A-Fa-f]+\z") && data.Length % 2 == 0)
                dataBytes = Org.BouncyCastle.Utilities.Encoders.Hex.Decode(data);
            else
                dataBytes = Encoding.UTF8.GetBytes(data);

            return SignDataCms_NoAttrs(certDerPath, keyPath, keyPassword, dataBytes, "DER");
        }

        public static byte[] SignDataCms_NoAttrs(string certDerPath, string keyPath, string keyPassword, byte[] data, string encoding)
        {
            string enc = string.IsNullOrWhiteSpace(encoding) ? "DER" : encoding;

            // 1) 인증서/개인키
            var bcCert = new Org.BouncyCastle.X509.X509CertificateParser()
                .ReadCertificate(System.IO.File.ReadAllBytes(certDerPath));
            var privKey = GetPrivateKey(keyPath, keyPassword);

            // 2) 서명 알고리즘(OID 매핑 준비)
            string sigAlg = ResolveSignatureAlgorithm(privKey); // 예: "SHA256withRSA", "SHA256withECDSA"

            Org.BouncyCastle.Asn1.DerObjectIdentifier digestOid;
            Org.BouncyCastle.Asn1.DerObjectIdentifier sigOid;

            bool isRsa = privKey is Org.BouncyCastle.Crypto.Parameters.RsaKeyParameters;

            if (sigAlg.IndexOf("SHA256", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                digestOid = Org.BouncyCastle.Asn1.Nist.NistObjectIdentifiers.IdSha256; // 2.16.840.1.101.3.4.2.1
                sigOid = isRsa
                    ? Org.BouncyCastle.Asn1.Pkcs.PkcsObjectIdentifiers.Sha256WithRsaEncryption // 1.2.840.113549.1.1.11
                    : Org.BouncyCastle.Asn1.X9.X9ObjectIdentifiers.ECDsaWithSha256;            // 1.2.840.10045.4.3.2
            }
            else if (sigAlg.IndexOf("SHA1", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                digestOid = Org.BouncyCastle.Asn1.Oiw.OiwObjectIdentifiers.IdSha1;             // 1.3.14.3.2.26
                sigOid = isRsa
                    ? Org.BouncyCastle.Asn1.Pkcs.PkcsObjectIdentifiers.Sha1WithRsaEncryption   // 1.2.840.113549.1.1.5
                    : Org.BouncyCastle.Asn1.X9.X9ObjectIdentifiers.ECDsaWithSha1;              // 1.2.840.10045.4.1
            }
            else
            {
                throw new NotSupportedException($"지원하지 않는 해시: {sigAlg}");
            }

            // 3) 실제 서명 (속성 없이 원문에 직접 서명)
            var signer = Org.BouncyCastle.Security.SignerUtilities.GetSigner(sigAlg);
            signer.Init(true, privKey);
            signer.BlockUpdate(data, 0, data.Length);
            byte[] signature = signer.GenerateSignature();

            // 4) AlgorithmIdentifier들
            var digAlgId = new Org.BouncyCastle.Asn1.X509.AlgorithmIdentifier(
                digestOid, Org.BouncyCastle.Asn1.DerNull.Instance);

            var sigAlgId = new Org.BouncyCastle.Asn1.X509.AlgorithmIdentifier(
                sigOid, isRsa ? Org.BouncyCastle.Asn1.DerNull.Instance : null); // ECDSA는 보통 파라미터 생략

            // 5) SignerIdentifier (issuerAndSerialNumber)
            var sid = new Org.BouncyCastle.Asn1.Cms.IssuerAndSerialNumber(
                bcCert.IssuerDN, bcCert.SerialNumber);

            // 6) 여기서 **SignerInfo 클래스를 쓰지 않고** 직접 SEQUENCE 구성
            //    SignerInfo ::= SEQUENCE {
            //        version CMSVersion (1),
            //        sid SignerIdentifier (issuerAndSerialNumber),
            //        digestAlgorithm AlgorithmIdentifier,
            //        signatureAlgorithm AlgorithmIdentifier,
            //        signature OCTET STRING
            //    }
            var siVec = new Org.BouncyCastle.Asn1.Asn1EncodableVector();
            siVec.Add(new Org.BouncyCastle.Asn1.DerInteger(1)); // issuerAndSerialNumber → version 1
            siVec.Add(sid);
            siVec.Add(digAlgId);
            // signedAttrs/unsignedAttrs 없이 direct-signature
            siVec.Add(sigAlgId);
            siVec.Add(new Org.BouncyCastle.Asn1.DerOctetString(signature));
            var signerInfoSeq = new Org.BouncyCastle.Asn1.DerSequence(siVec);

            // 7) digestAlgorithms, certificates, encapContentInfo, signerInfos
            var digestAlgos = new Org.BouncyCastle.Asn1.DerSet(digAlgId);
            var certSet = new Org.BouncyCastle.Asn1.DerSet(bcCert.CertificateStructure);

            // encapContentInfo: (1.8.9에서는 ContentInfo로 전달)
            var encapContentInfo = new Org.BouncyCastle.Asn1.Cms.ContentInfo(
                Org.BouncyCastle.Asn1.Pkcs.PkcsObjectIdentifiers.Data,
                new Org.BouncyCastle.Asn1.BerOctetString(data)); // attached

            var signerInfos = new Org.BouncyCastle.Asn1.DerSet(signerInfoSeq);

            var sd = new Org.BouncyCastle.Asn1.Cms.SignedData(
                digestAlgos,                 // SET OF AlgorithmIdentifier
                encapContentInfo,            // ContentInfo (data + eContent)
                certSet,                     // CertificateSet
                null,                        // crls
                signerInfos);                // SET OF SignerInfo(=DerSequence)

            var outer = new Org.BouncyCastle.Asn1.Cms.ContentInfo(
                Org.BouncyCastle.Asn1.Pkcs.PkcsObjectIdentifiers.SignedData,
                sd);

            return enc.Equals("BER", StringComparison.OrdinalIgnoreCase)
                ? outer.GetEncoded("BER")
                : outer.GetEncoded("DER");
        }

        private static string ResolveSignatureAlgorithm(AsymmetricKeyParameter privKey)
        {
            if (privKey is Org.BouncyCastle.Crypto.Parameters.RsaKeyParameters)
                return "SHA256withRSA";
            if (privKey is Org.BouncyCastle.Crypto.Parameters.ECPrivateKeyParameters)
                return "SHA256withECDSA";
            // 필요 시 DSA 등 추가
            throw new NotSupportedException("지원하지 않는 키 알고리즘입니다.");
        }

        //  주어진 공개키와 개인키가 맞는짝인지 검토한다.
        public static bool IsKeyPairMatch(string certpath, string certPri, string password)
        {
            try
            {
                AsymmetricKeyParameter pub = GetPublicKey(certpath);
                AsymmetricKeyParameter pri = GetPrivateKey(certPri, password);
                return IsKeyPairMatch(pub, pri);
            }
            catch
            {
                throw;
            }
        }

        //  주어진 공개키와 개인키가 맞는짝인지 검토한다.
        public static bool IsKeyPairMatch(AsymmetricKeyParameter publicKey, AsymmetricKeyParameter privateKey)
        {
            // 1) RSA: modulus 비교
            if (publicKey is RsaKeyParameters rsaPub && privateKey is RsaKeyParameters rsaPriv)
            {
                var privModulus = rsaPriv.IsPrivate
                    ? ((RsaPrivateCrtKeyParameters)rsaPriv).Modulus
                    : rsaPriv.Modulus;
                return privModulus.Equals(rsaPub.Modulus);
            }

            // 2) EC: 공개점 Q 비교
            if (publicKey is ECPublicKeyParameters ecPub && privateKey is ECPrivateKeyParameters ecPriv)
            {
                var qFromPriv = ecPub.Parameters.G.Multiply(ecPriv.D).Normalize();
                return qFromPriv.Equals(ecPub.Q.Normalize());
            }

            // 3) 그 외 키 타입: 서명 → 검증으로 확인
            try
            {
                // 임의 데이터
                byte[] msg = Encoding.UTF8.GetBytes("KeyPairTest" + Guid.NewGuid());
                string sigAlg = null;

                // 키 타입에 맞춰 서명 알고리즘 선택
                if (privateKey is DsaPrivateKeyParameters) sigAlg = "SHA256withDSA";
                else if (privateKey is RsaKeyParameters) sigAlg = "SHA256withRSA";
                else if (privateKey is ECPrivateKeyParameters) sigAlg = "SHA256withECDSA";
                // 필요하다면 더 추가...
                if (sigAlg == null) return false;

                // Sign
                ISigner signer = SignerUtilities.GetSigner(sigAlg);
                signer.Init(true, privateKey);
                signer.BlockUpdate(msg, 0, msg.Length);
                byte[] sig = signer.GenerateSignature();

                // Verify
                ISigner verifier = SignerUtilities.GetSigner(sigAlg);
                verifier.Init(false, publicKey);
                verifier.BlockUpdate(msg, 0, msg.Length);
                return verifier.VerifySignature(sig);
            }
            catch
            {
                return false;
            }
        }

        //  개인키에 맞는 비밀번호인지 검증한다.
        public static bool VerifyPrivateKeyPassword(string keyFilePath, string password)
        {
            try
            {
                // 개인키와 비번이 맞지 않는다면 개인키 생성시 예외가 발생한다.
                var key = GetPrivateKey(keyFilePath, password);
                return true;
            }
            catch
            {
                return false;
            }
            
        }

        public static DateTime GetPfxNotAfterDate(string pfxPath, string password)
        {
            try
            {
                // 비밀번호가 틀리면 이 생성자에서 CryptographicException이 발생한다.
                var cert = new X509Certificate2(pfxPath, password,
               X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);
                {
                    return cert.NotAfter;  // 유효 만료일
                }
            }
            catch { throw; }
        }

        //  pfx파일에 맞는 비밀번호인지 검증한다.
        public static bool VerifyPfxPassword(string pfxPath, string password)
        {
            try
            {
                // 비밀번호가 틀리면 이 생성자에서 CryptographicException이 발생한다.
                var cert = new X509Certificate2(pfxPath, password,
               X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);
                {
                    // (선택) PrivateKey 접근까지 시도해서 실제로 키를 얻을 수 있는지도 확인
                    var hasKey = cert.HasPrivateKey;
                    return hasKey;
                }
            }
            catch (CryptographicException)
            {
                // 잘못된 비밀번호거나 파일 포맷이 올바르지 않을 때
                return false;
            }
        }

        //  홈택스만을 위해 만든 로직이다.
        public static string GetRValue(string privateKeyPath, string password)
        {
            // 1) GetPrivateKey() 로 바로 못 읽으므로 plain 바이트 구하기
            byte[] plain = GetPrivateKeyPlain(privateKeyPath, password);
            if (plain == null) return null;

            // 2) PKCS#8 ASN.1 파싱
            Asn1Object asn1Object = Asn1Object.FromByteArray(plain);
            Asn1Sequence seq = (Asn1Sequence)asn1Object;

            for (int i = 0; i < seq.Count; i++)
            {
                if (seq[i] is Asn1TaggedObject tagged && tagged.TagNo == 0)
                {
                    Asn1Set attrs = Asn1Set.GetInstance(tagged, false);
                    for (int j = 0; j < attrs.Count; j++)
                    {
                        Asn1Sequence attr = (Asn1Sequence)attrs[j];
                        if (attr[0] is DerObjectIdentifier oid &&
                            oid.Id == "1.2.410.200004.10.1.1.3")
                        {
                            Asn1Set valSet = Asn1Set.GetInstance(attr[1]);
                            if (valSet[0] is DerBitString bits)
                                return Convert.ToBase64String(bits.GetOctets());
                        }
                    }
                }
            }
            return null;
        }
       
        // id-randomNum 추출
        public static byte[] ExtractVidRandomFromPkcs8(string keyFilePath, string password)
        {
            // GetPrivateKey 호출 시 원본 pkInfo를 같이 받는다
            var privKey = GetPrivateKey(keyFilePath, password, out var pkInfo);

            var OidKisaRandomNum = new DerObjectIdentifier("1.2.410.200004.10.1.1.3");

            // ★ 여기서 pkInfo는 "원본"이라 attributes가 유지됨
            Asn1Set attrs = pkInfo.Attributes;
            if (attrs == null) return null;

            for (int i = 0; i < attrs.Count; i++)
            {
                var seq = Asn1Sequence.GetInstance(attrs[i]);
                var oid = DerObjectIdentifier.GetInstance(seq[0]);
                if (!oid.Equals(OidKisaRandomNum)) continue;

                var set = Asn1Set.GetInstance(seq[1]);
                if (set.Count < 1) continue;

                var val = set[0].ToAsn1Object();
                if (val is DerBitString bs) return bs.GetBytes();
                if (val is DerOctetString os) return os.GetOctets();
                if (val is DerPrintableString ps) return Encoding.ASCII.GetBytes(ps.GetString());
                if (val is DerUtf8String us) return Encoding.UTF8.GetBytes(us.GetString());
            }
            return null;
        }
        public static byte[] ExtractVidRandomFromPkcs8(byte[] pkcs8Bytes)
        {
            if (pkcs8Bytes == null || pkcs8Bytes.Length == 0)
                throw new ArgumentException("pkcs8Bytes is null or empty");

            // 1. ASN.1 구조 파싱 → PrivateKeyInfo
            PrivateKeyInfo pkInfo = PrivateKeyInfo.GetInstance(Asn1Object.FromByteArray(pkcs8Bytes));

            // 2. KISA VID_RANDOM OID 정의
            var OidVidRandom = new DerObjectIdentifier("1.2.410.200004.10.1.1.3");

            // 3. attributes (SET OF Attribute) 접근
            Asn1Set attrs = pkInfo.Attributes;
            if (attrs == null || attrs.Count == 0)
                return null;

            // 4. 반복 탐색
            for (int i = 0; i < attrs.Count; i++)
            {
                // Attribute ::= SEQUENCE { type OBJECT IDENTIFIER, values SET OF AttributeValue }
                var seq = attrs[i] as Asn1Sequence;
                if (seq == null || seq.Count != 2)
                    continue;

                var oid = DerObjectIdentifier.GetInstance(seq[0]);
                if (!oid.Equals(OidVidRandom))
                    continue;

                var set = Asn1Set.GetInstance(seq[1]);
                if (set == null || set.Count == 0)
                    continue;

                // 값 파싱 (DER 타입마다 대응)
                var val = set[0].ToAsn1Object();
                switch (val)
                {
                    case DerBitString bs:
                        return bs.GetBytes();
                    case DerOctetString os:
                        return os.GetOctets();
                    case DerPrintableString ps:
                        return Encoding.ASCII.GetBytes(ps.GetString());
                    case DerUtf8String us:
                        return Encoding.UTF8.GetBytes(us.GetString());
                }
            }

            return null;
        }
        public static byte[] ExtractVidRandomFromPfx(string pfxPath, string password)
        {
            byte[] pfxBytes = File.ReadAllBytes(pfxPath);
            Pfx pfx = Pfx.GetInstance(Asn1Object.FromByteArray(pfxBytes));

            Org.BouncyCastle.Asn1.Pkcs.ContentInfo[] contentInfos = AuthenticatedSafe.GetInstance(
                Asn1Sequence.GetInstance(
                    Asn1OctetString.GetInstance(pfx.AuthSafe.Content).GetOctets()
                )
            ).GetContentInfo();

            foreach (Org.BouncyCastle.Asn1.Pkcs.ContentInfo contentInfo in contentInfos)
            {
                byte[] scBytes = null;

                if (contentInfo.ContentType.Equals(PkcsObjectIdentifiers.Data))
                {
                    scBytes = Asn1OctetString.GetInstance(contentInfo.Content).GetOctets();
                }
                else if (contentInfo.ContentType.Equals(PkcsObjectIdentifiers.EncryptedData))
                {
                    var encData = Org.BouncyCastle.Asn1.Cms.EncryptedData.GetInstance(Asn1Sequence.GetInstance(contentInfo.Content));
                    var eciSeq = Asn1Sequence.GetInstance(encData.EncryptedContentInfo);
                    AlgorithmIdentifier algId = AlgorithmIdentifier.GetInstance(eciSeq[1]);
                    Asn1TaggedObject tagged = Asn1TaggedObject.GetInstance(eciSeq[2]);
                    byte[] encContent = Asn1OctetString.GetInstance(tagged, false).GetOctets();

                    var pbeParams = Pkcs12PbeParams.GetInstance(algId.Parameters);
                    var cipherParams = CreatePkcs12CipherParams(
                        algId.ObjectID.Id,
                        pbeParams.GetIV(),
                        pbeParams.Iterations.IntValue,
                        password
                    );

                    IBufferedCipher cipher = new PaddedBufferedBlockCipher(new CbcBlockCipher(new DesEdeEngine()));
                    cipher.Init(false, cipherParams);
                    scBytes = cipher.DoFinal(encContent);
                }
                else
                {
                    continue;
                }

                if (scBytes == null) continue;

                Asn1Sequence seq = Asn1Sequence.GetInstance(Asn1Object.FromByteArray(scBytes));
                foreach (Asn1Encodable enc in seq)
                {
                    SafeBag bag = SafeBag.GetInstance(enc);

                    // 1. BagAttributes에서 OID 찾아보기
                    var found = FindVidRandomInAttributes(bag.BagAttributes);
                    if (found != null) return found;

                    // 2. ShroudedKeyBag → 복호화 후 PKCS#8 Attributes 확인
                    if (bag.BagID.Equals(PkcsObjectIdentifiers.Pkcs8ShroudedKeyBag))
                    {
                        try
                        {
                            EncryptedPrivateKeyInfo encPriv = EncryptedPrivateKeyInfo.GetInstance(bag.BagValue);
                            AlgorithmIdentifier algId = encPriv.EncryptionAlgorithm;
                            Pkcs12PbeParams pbeParams = Pkcs12PbeParams.GetInstance(algId.Parameters);

                            ICipherParameters cipherParams = CreatePkcs12CipherParams(
                                algId.ObjectID.Id,
                                pbeParams.GetIV(),
                                pbeParams.Iterations.IntValue,
                                password
                            );

                            IBufferedCipher cipher = new PaddedBufferedBlockCipher(new CbcBlockCipher(new DesEdeEngine()));
                            cipher.Init(false, cipherParams);

                            byte[] plain = cipher.DoFinal(encPriv.GetEncryptedData());
                            PrivateKeyInfo pki = PrivateKeyInfo.GetInstance(Asn1Object.FromByteArray(plain));

                            var found2 = FindVidRandomInAttributes(pki.Attributes);
                            if (found2 != null) return found2;
                        }
                        catch { }
                    }
                }
            }

            return null; // VID_RANDOM not found
        }
        private static byte[] FindVidRandomInAttributes(Asn1Set attrs)
        {
            if (attrs == null) return null;
            foreach (Asn1Encodable enc in attrs)
            {
                try
                {
                    Asn1Sequence seq = Asn1Sequence.GetInstance(enc);
                    DerObjectIdentifier oid = DerObjectIdentifier.GetInstance(seq[0]);
                    if (!oid.Id.Equals("1.2.410.200004.10.1.1.3")) continue;

                    Asn1Set set = Asn1Set.GetInstance(seq[1]);
                    if (set.Count < 1) continue;
                    Asn1Object valObj = set[0].ToAsn1Object();

                    if (valObj is DerOctetString os) return os.GetOctets();
                    if (valObj is DerBitString bs) return bs.GetBytes();
                    if (valObj is DerPrintableString ps) return Encoding.ASCII.GetBytes(ps.GetString());
                }
                catch { continue; }
            }
            return null;
        }
        private static ICipherParameters CreatePkcs12CipherParams(string algorithmOid, byte[] salt, int iterationCount, string password)
        {
            byte[] pwBytes = Pkcs12PasswordToBytes(password);
            Pkcs12ParametersGenerator generator = new Pkcs12ParametersGenerator(new Sha1Digest());
            generator.Init(pwBytes, salt, iterationCount);

            if (algorithmOid == "1.2.840.113549.1.12.1.3") // PBEWithSHAAnd3-KeyTripleDES-CBC
                return generator.GenerateDerivedParameters("DESEDE", 192, 64);

            if (algorithmOid == "1.2.840.113549.1.12.1.1") // PBEWithSHAAnd128BitRC2-CBC
                return generator.GenerateDerivedParameters("RC2", 128, 64);

            throw new NotSupportedException("Unsupported OID: " + algorithmOid);
        }
        private static byte[] Pkcs12PasswordToBytes(string password)
        {
            if (password == null) return new byte[2];
            var chars = password.ToCharArray();
            var bytes = new byte[(chars.Length + 1) * 2];
            Encoding.BigEndianUnicode.GetBytes(chars, 0, chars.Length, bytes, 0);
            return bytes;
        }

        // plain PKCS#8 바이트만 반환하는 헬퍼
        // plain PKCS#8 바이트만 반환하는 헬퍼 (수정된 버전)
        private static byte[] GetPrivateKeyPlain(string keyFilePath, string password)
        {
            byte[] encoded = File.ReadAllBytes(keyFilePath);
            Asn1Sequence seq;
            using (var ain = new Asn1InputStream(encoded))
                seq = (Asn1Sequence)ain.ReadObject();

            var encInfo = EncryptedPrivateKeyInfo.GetInstance(seq);
            var algId = encInfo.EncryptionAlgorithm;
            var cipherText = encInfo.GetEncryptedData();
            byte[] plain;

            // [수정됨] PBES2 처리 (최신 인증서 포맷)
            if (algId.Algorithm.Equals(PkcsObjectIdentifiers.IdPbeS2))
            {
                var p2params = (Asn1Sequence)algId.Parameters;
                var kdfAlgId = AlgorithmIdentifier.GetInstance(p2params[0]);
                var kdfParams = Pbkdf2Params.GetInstance(kdfAlgId.Parameters);

                byte[] salt = kdfParams.GetSalt();
                int iter = kdfParams.IterationCount.IntValue;

                var encSchemeAlgId = AlgorithmIdentifier.GetInstance(p2params[1]);
                byte[] ivPbes2 = Asn1OctetString.GetInstance(encSchemeAlgId.Parameters).GetOctets();

                var gen = new Pkcs5S2ParametersGenerator();
                gen.Init(PbeParametersGenerator.Pkcs5PasswordToBytes(password.ToCharArray()), salt, iter);

                // PBES2에서는 보통 키 길이를 명시적으로 생성합니다. (SEED는 128비트나, PBKDF2 파생에 따라 256을 쓰기도 함)
                // 기존 코드의 256 설정을 유지합니다.
                var keyParam = (KeyParameter)gen.GenerateDerivedParameters(256);

                // =========================================================================
                // [추가된 로직] OID 문자열을 BouncyCastle이 인식하는 알고리즘 이름으로 변환
                // =========================================================================
                string algorithmOid = encSchemeAlgId.Algorithm.Id;
                string cipherName;

                if (algorithmOid == "1.2.410.200004.1.4")
                {
                    // KISA SEED-CBC
                    cipherName = "SEED/CBC/PKCS7Padding";
                }
                else if (algorithmOid == "1.2.410.200004.1.42")
                {
                    // KISA ARIA-CBC (혹시 모를 호환성 추가)
                    cipherName = "ARIA/CBC/PKCS7Padding";
                }
                else
                {
                    // 그 외 표준 알고리즘 (AES 등)은 OID나 이름 그대로 시도
                    // 만약 여기서도 에러가 나면 해당 OID에 맞는 이름을 매핑해줘야 합니다.
                    cipherName = algorithmOid + "/CBC/PKCS7Padding";
                }

                var cipher = CipherUtilities.GetCipher(cipherName);
                cipher.Init(false, new ParametersWithIV(keyParam, ivPbes2));
                plain = cipher.DoFinal(cipherText);
            }
            // 기존 구형 NPKI 포맷 (SEED-CBC with SHA1 등)
            else if (algId.Algorithm.Equals(new DerObjectIdentifier("1.2.410.200004.1.15")))
            {
                var p = (Asn1Sequence)algId.Parameters;
                byte[] salt = Asn1OctetString.GetInstance(p[0]).GetOctets();
                int iter = ((DerInteger)p[1]).Value.IntValue;

                IDigest sha1 = new Sha1Digest();
                byte[] dk = new byte[sha1.GetDigestSize()];
                sha1.BlockUpdate(System.Text.Encoding.ASCII.GetBytes(password), 0, password.Length);
                sha1.BlockUpdate(salt, 0, salt.Length);
                sha1.DoFinal(dk, 0);

                for (int i = 1; i < iter; i++)
                {
                    sha1.Reset();
                    sha1.BlockUpdate(dk, 0, dk.Length);
                    sha1.DoFinal(dk, 0);
                }

                byte[] keyData = new byte[16];
                byte[] digestPart = new byte[4];
                Array.Copy(dk, 0, keyData, 0, 16);
                Array.Copy(dk, 16, digestPart, 0, 4);

                sha1.Reset();
                sha1.BlockUpdate(digestPart, 0, digestPart.Length);
                byte[] fullDigest = new byte[sha1.GetDigestSize()];
                sha1.DoFinal(fullDigest, 0);

                byte[] iv = new byte[16];
                Array.Copy(fullDigest, 0, iv, 0, 16);

                // 구형 포맷의 특이 케이스 (기존 로직 유지)
                if (algId.Algorithm.Equals(new DerObjectIdentifier("1.2.410.200004.1.4")))
                    iv = System.Text.Encoding.ASCII.GetBytes("012345678912345");

                var cipher = CipherUtilities.GetCipher("SEED/CBC/PKCS7Padding");
                cipher.Init(false, new ParametersWithIV(new KeyParameter(keyData), iv));
                plain = cipher.DoFinal(cipherText);
            }
            else
            {
                throw new NotSupportedException("지원되지 않는 암호화 스킴: " + algId.Algorithm.Id);
            }

            return plain;
        }

        // === Helpers ===
        private sealed class PwFinder : IPasswordFinder
        {
            private readonly char[] pw;
            public PwFinder(string s) { pw = (s ?? string.Empty).ToCharArray(); }
            public char[] GetPassword() => pw;
        }

        private sealed class FixedAttributeTableGenerator : CmsAttributeTableGenerator
        {
            private readonly Org.BouncyCastle.Asn1.Cms.AttributeTable attributes;

            public FixedAttributeTableGenerator(Org.BouncyCastle.Asn1.Cms.AttributeTable attributes)
            {
                this.attributes = attributes;
            }

            public Org.BouncyCastle.Asn1.Cms.AttributeTable GetAttributes(IDictionary parameters)
            {
                // 여기서 필요에 맞게 AttributeTable 반환
                return attributes;
            }
        }

        //  16진수로 변경해준다.
        public static string ConvertHexVersion(string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return string.Empty;

            string ConvertPart(string part)
            {
                part = part.Trim();

                // 10진수 -> 16진수(대문자)
                if (part.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                    part = part.Substring(2);

                // 우선 10진수 시도
                if (ulong.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dec))
                    return dec.ToString("X");

                // 실패하면 16진수로 해석 후 표준화(대문자)
                if (ulong.TryParse(part, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var hexAsDec))
                    return hexAsDec.ToString("X");

                throw new FormatException($"잘못된 숫자 형식: '{part}'");
            }

            // 버전 문자열 처리 (예: "1.2.3.4")
            if (str.Contains("."))
                return string.Join(".", str.Split('.').Select(ConvertPart));

            // 단일 값
            return ConvertPart(str);
        }

        //  16진수로 변경해준다.
        public static string ConvertHexVersion(Org.BouncyCastle.Math.BigInteger bigInteger)
        {
            return bigInteger.ToString(16).ToUpperInvariant();
        }
        //  Sign()의 상세버전.. 더 섬세한 컨트롤이 필요할때 사용한다.
        private static byte[] SignWithDerKey(string certPath, string keyPath, string password, byte[] data)
        {
            try
            {
                AsymmetricKeyParameter publickey = GetPublicKey(certPath);
                AsymmetricKeyParameter privatekey = GetPrivateKey(keyPath, password);
                return Sign(privatekey, data);
            }
            catch
            {
                throw;
            }
        }

        //  Sign()의 상세버전.. 더 섬세한 컨트롤이 필요할때 사용한다.
        private static byte[] SignWithDerKey(AsymmetricKeyParameter publicKey, AsymmetricKeyParameter privateKey, byte[] data)
        {
            // 1) 키 타입에 따라 서명 알고리즘 결정
            string sigAlg;
            if (privateKey is Org.BouncyCastle.Crypto.Parameters.RsaKeyParameters)
            {
                sigAlg = "SHA256withRSA";
            }
            else if (privateKey is Org.BouncyCastle.Crypto.Parameters.ECPrivateKeyParameters)
            {
                sigAlg = "SHA256withECDSA";
            }
            else
            {
                throw new NotSupportedException(
                    $"지원하지 않는 키 타입: {privateKey.GetType().Name}");
            }

            // 2) ISigner 생성 및 초기화
            ISigner signer = SignerUtilities.GetSigner(sigAlg);
            signer.Init(true, privateKey);

            // 3) 데이터 업데이트 후 서명 생성
            signer.BlockUpdate(data, 0, data.Length);
            return signer.GenerateSignature();
        }

        //  Sign()의 상세버전.. 더 섬세한 컨트롤이 필요할때 사용한다.
        private static byte[] SignFromCertAndKey(string certPath, string keyPath, string password, byte[] data)
        {
            // 1) 인증서에서 공개키 로드 (알고리즘 판단용)
            var certBytes = File.ReadAllBytes(certPath);
            var certParser = new X509CertificateParser();
            Org.BouncyCastle.X509.X509Certificate cert = certParser.ReadCertificate(certBytes);
            AsymmetricKeyParameter pubKey = cert.GetPublicKey();

            // 2) 개인키 복호화/로드
            AsymmetricKeyParameter privKey = GetPrivateKey(keyPath, password);

            // 3) 서명 알고리즘 선택 (키 타입에 따라)
            string sigAlg;
            if (privKey is Org.BouncyCastle.Crypto.Parameters.RsaKeyParameters)
            {
                // RSA 키 → SHA256withRSA (필요 시 SHA1withRSA 등 변경)
                sigAlg = "SHA256withRSA";
            }
            else if (privKey is Org.BouncyCastle.Crypto.Parameters.ECPrivateKeyParameters)
            {
                // ECDSA 키 → SHA256withECDSA
                sigAlg = "SHA256withECDSA";
            }
            else
            {
                throw new NotSupportedException("지원하지 않는 키 타입: " + privKey.GetType().Name);
            }

            // 4) ISigner 초기화
            ISigner signer = SignerUtilities.GetSigner(sigAlg);
            signer.Init(true, privKey);

            // 5) 데이터 서명
            signer.BlockUpdate(data, 0, data.Length);
            return signer.GenerateSignature();
        }

        // PemReader용 패스워드 공급자
        private class PasswordFinder : IPasswordFinder
        {
            readonly char[] Pw;
            public PasswordFinder(string pw) => Pw = pw.ToCharArray();
            public char[] GetPassword() => Pw;
        }
    }
}

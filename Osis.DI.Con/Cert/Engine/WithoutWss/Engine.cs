using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

using Osis.DI.Con.Cert.Engine.Interface;

namespace Osis.DI.Con.Cert.Engine.WithoutWss
{
    public class Engine: IEngine
    {
        public void Connect() { }

        public string GetHarddiskCertList()
        {
            try
            {
                string certFolders = Tools_FindCerts.FindCertsInHarddisk();
                return certFolders;
            }
            catch { throw; }
        }
        public string GetMovableCertList()
        {
            try
            {
                //직접 선택하라고 하자
                DriveInfo[] drives = DriveInfo.GetDrives();
                string certFolders = "";
                foreach (DriveInfo drive in drives)
                {
                    if (drive.DriveType == DriveType.Removable && drive.IsReady)//  이동식 usb, 등 탈부착 디스크
                    {
                        try
                        {
                            certFolders += Tools_FindCerts.FindCertsInMovabledisk(drive.RootDirectory.ToString());
                        }
                        catch { throw; }
                    }
                }
                return certFolders;
            }
            catch { throw; }
        }

        // 키 검색 중 복호화하는 경우까지 하나의 검증 범위로 처리한다.
        public bool VerifyPassword(DataRow selectedRow, String password)
        {
            if (selectedRow == null) throw new ArgumentNullException("selectedRow");
            try
            {
                string certpath = selectedRow["위치"].ToString();
                string keypath = Osis.DI.Tools.Sign.SignTool.FindKeyFile(certpath, password);
                if (string.IsNullOrEmpty(keypath))
                    throw new InvalidOperationException("인증서에 대응하는 개인키 파일을 찾을 수 없습니다.");

                // Con은 bool 결과만 받는다. 암호화 객체는 Tools 내부에서 처리한다.
                return Osis.DI.Tools.Sign.SignTool.VerifyPrivateKeyPassword(keypath, password);
            }
            catch (Exception error)
            {
                if (IsDecryptionFailure(error)) return false;
                throw;
            }
        }

        private static bool IsDecryptionFailure(Exception error)
        {
            // 메시지 문자열로 판별하지 않는다. Tools의 암호화 라이브러리에
            // Con이 직접 참조를 추가하지 않도록 예외의 정규 타입명을 확인한다.
            // 복호화 실패는 잘못된 암호뿐 아니라 키 손상으로도 발생할 수 있다.
            if (error is System.Security.Cryptography.CryptographicException)
                return true;
            for (Type type = error.GetType(); type != null; type = type.BaseType)
            {
                if (type.FullName == "Org.BouncyCastle.Crypto.InvalidCipherTextException")
                    return true;
            }
            return false;
        }

        public bool VerifyPasswordPfx(string pfxPath, string certpw)
        {
            try
            {
                bool result = Osis.DI.Tools.Sign.SignTool.VerifyPfxPassword(pfxPath, certpw);
                return result;
            }
            catch
            {
                throw;
            }
        }
    }
}

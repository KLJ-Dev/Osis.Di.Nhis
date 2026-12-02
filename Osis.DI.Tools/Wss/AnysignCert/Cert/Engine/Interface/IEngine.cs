using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Engine.Interface
{
    public interface IEngine
    {
        void Connect();
        string GetHarddiskCertList();
        string GetMovableCertList();
        bool VerifyPassword(DataRow selectedRow, String password);
        bool VerifyPasswordPfx(string pfxPath, string certpw);
    }
}

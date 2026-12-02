using Osis.DI.Con.Nhis.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Osis.DI.Tools.Sign;

namespace Osis.DI.Con.Nhis
{
    public partial class Login
    {
        public void GetSignData(string certinfo, string certpw, string signdata, out string sign_msg)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string extractReturnValue(string wssResult)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_RetrieveMain_XX()
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_BusinessSignLOGIN_Do(string ediappsessionidvalue, string signedmsg)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private Dictionary<string, string> Edi_GetFirmSym(string retrieveMainResponseText)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private void Edi_LoginChange(string firmSym, string unitFirmSym, string mdtFirmNm, string mdtFirmMgmtNo)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private Dictionary<string, object> Edi_IsFirmCompany(string firmSym, string unitFirmSym, string srchType, string mdtFirmMgmtNo, string mdtFirmNm)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_BusinessChangeLogin(string firmSym, string unitFirmSym, string firmNm, string firmMgmtNo)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

    }
}

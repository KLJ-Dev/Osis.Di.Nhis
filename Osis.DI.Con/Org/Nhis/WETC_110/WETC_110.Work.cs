using Osis.DI.Con.Nhis.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Osis.DI.Con.Nhis
{
    public partial class WETC_110
    {
        public static string DecodeFromUrlEncoding(string input)
        {
            // UTF-8 인코딩 명시적으로 지정
            string decodedString = HttpUtility.UrlDecode(input, Encoding.UTF8);
            return decodedString;
        }

        private string Edi_Main_Gubun()
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_Webedi_Install()
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_MainNoXecure(string body)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_Fsp_Cmd_CommonLoginProc(string gvAuth, string gvBslcMgmtNo, string gvFirmSym, string gvUnitFirmSym, string gvYkiho)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private void Edi_Fsp_Cmd_Execute00(string wmonid,
                                   string xtvid, string localip, string ssotoken, string mdt_yn,
                                   string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                   string checkstr, string GV_AUTH)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_Fsp_Cmd_SI4INFO_001(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                       string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                       string checkstr, string gv_auth, string ds_cond)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private void Edi_Fsp_Cmd_NoticeAlert(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                     string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                     string checkstr, string gv_auth)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private void Edi_Fsp_Cmd_Execute01(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                           string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                           string checkstr, string gv_auth)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private string Edi_Fsp_Cmd_Execute02(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                           string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                           string checkstr, string gv_auth,
                                           string docid, string prog_stat, string from_date, string to_date,
                                           string ds_Si4nFirmInfo)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }

        private Dictionary<string, string> GetComInfo(string htmltext)
        {
            // 상용 프로그램의 핵심 업무 로직으로 공개 대상에서 제외했습니다.
            throw new NotSupportedException("상용 업무 로직은 공개용 소스에서 제공하지 않습니다.");
        }
    }
}

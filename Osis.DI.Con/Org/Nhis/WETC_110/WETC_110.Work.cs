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
            try
            {
                string url = "https://edi.nhis.or.kr/webedi/main/main_gubun.jsp?openPage=WE::WETC_110.xml";

                // 원문 헤더 그대로 반영
                this.AuthManager.HttpsTool.Url = url;
                this.AuthManager.HttpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
                this.AuthManager.HttpsTool.Header.Add("Accept", "application/xml, application/xhtml+xml, */*");
                this.AuthManager.HttpsTool.Header.Add("Content-Type", "text/html");

                return this.AuthManager.HttpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string Edi_Webedi_Install()
        {
            try
            {
                string url = "https://edi.nhis.or.kr/webedi/mi/setup/install.jsp?openPage=WE::WETC_110.xml&openType=";

                // 원문 헤더 그대로 반영
                this.AuthManager.HttpsTool.Url = url;
                this.AuthManager.HttpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
                this.AuthManager.HttpsTool.Header.Add("Accept", "application/xml, application/xhtml+xml, */*");
                this.AuthManager.HttpsTool.Header.Add("Content-Type", "text/html");

                return this.AuthManager.HttpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string Edi_MainNoXecure(string body)
        {
            try
            {
                string url = "https://edi.nhis.or.kr/webedi/MainNoXecure?INPUT_CONTENT=SSV&charset=UTF-8";

                // 원문 헤더 그대로 반영
                this.AuthManager.HttpsTool.Url = url;
                this.AuthManager.HttpsTool.Body = body;
                this.AuthManager.HttpsTool.Header.Add("User-Agent", NhisSettings.UserAgent);
                this.AuthManager.HttpsTool.Header.Add("Accept", "application/xml, application/xhtml+xml, */*");
                this.AuthManager.HttpsTool.Header.Add("Content-Type", "text/html");

                return this.AuthManager.HttpsTool.Send();
            }
            catch
            {
                throw;
            }
        }

        private string Edi_Fsp_Cmd_CommonLoginProc(string gvAuth, string gvBslcMgmtNo, string gvFirmSym, string gvUnitFirmSym, string gvYkiho)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private void Edi_Fsp_Cmd_Execute00(string wmonid,
                                   string xtvid, string localip, string ssotoken, string mdt_yn,
                                   string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                   string checkstr, string GV_AUTH)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string Edi_Fsp_Cmd_SI4INFO_001(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                       string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                       string checkstr, string gv_auth, string ds_cond)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private void Edi_Fsp_Cmd_NoticeAlert(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                     string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                     string checkstr, string gv_auth)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private void Edi_Fsp_Cmd_Execute01(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                           string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                           string checkstr, string gv_auth)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private string Edi_Fsp_Cmd_Execute02(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                           string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                           string checkstr, string gv_auth,
                                           string docid, string prog_stat, string from_date, string to_date,
                                           string ds_Si4nFirmInfo)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }

        private Dictionary<string, string> GetComInfo(string htmltext)
        {
            // 비공개 소스: 상용 서비스의 상세 업무 로직은 공개하지 않습니다.
            throw new System.NotSupportedException("공개본에서는 해당 업무를 실행하지 않습니다.");
        }
    }
}

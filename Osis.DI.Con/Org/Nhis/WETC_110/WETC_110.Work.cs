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
            try
            {
                string body = "\n" +
                    "SSV:utf-8\u001E" +
                    $"fsp_action=COMMONAction\u001E" +
                    $"fsp_cmd=CommonLoginProc\u001E" +
                    $"GV_AUTH={gvAuth}\u001E" +
                    $"GV_PROG_ID=\u001E" +
                    $"fsp_logId=all\u001E" +
                    $"GV_BSLC_MGMT_NO={gvBslcMgmtNo}\u001E" +
                    $"GV_FIRM_SYM={gvFirmSym}\u001E" +
                    $"GV_UNIT_FIRM_SYM={gvUnitFirmSym}\u001E" +
                    $"GV_YKIHO={gvYkiho}\u001E" +
                    "Dataset:fsp_ds_cmd\u001E" +
                    "_RowType_..." + // 필드 생략
                    "\u001E\u001E";

                string mainnoxecure_HtmlDoc = Edi_MainNoXecure(body);

                string[] parts = Tools.SSV.SsvCsvHelper.SplitSSV(mainnoxecure_HtmlDoc);
                return $"Dataset:ds_cond\u001E{parts[7]}\u001E{parts[8]}\u001E";
            }
            catch
            {
                throw;
            }
        }

        private void Edi_Fsp_Cmd_Execute00(string wmonid,
                                   string xtvid, string localip, string ssotoken, string mdt_yn,
                                   string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                   string checkstr, string GV_AUTH)
        {
            try
            {
                string payload = "\n" +
                    "SSV:utf-8\u001E" +
                    "WMONID=" + wmonid + "\u001E" +
                    "XTVID=" + xtvid + "\u001E" +
                    "trustedNetwork=N\u001E" +
                    "nxKeyYnW=N\u001E" +
                    "lcoalIp=" + localip + "\u001E" +
                    "astxYn=N\u001E" +
                    "_main_user_id_=\u001E" +
                    "sabun=\u001E" +
                    "ssotoken=" + ssotoken + "\u001E" +
                    "mdt_yn=" + mdt_yn + "\u001E" +
                    "mdt_firm_sym=" + mdt_firm_sym + "\u001E" +
                    "mdt_unit_firm_sym=" + mdt_unit_firm_sym + "\u001E" +
                    "mdt_firm_mgmt_no=" + mdt_firm_mgmt_no + "\u001E" +
                    "checkstr=" + checkstr + "\u001E" +
                    "fsp_action=nDefaultAction\u001E" +
                    "fsp_cmd=execute\u001E" +
                    "GV_AUTH=" + GV_AUTH + "\u001E" +
                    "GV_PROG_ID=\u001E" +
                    "fsp_logId=all\u001E" +
                    "Dataset:fsp_ds_cmd\u001E" +
                    "_RowType_\u001FTX_NAME:string(100)\u001FTYPE:string(10)\u001FSQL_ID:string(200)\u001FKEY_SQL_ID:string(200)\u001FKEY_INCREMENT:INT(10)\u001FCALLBACK_SQL_ID:STRING(200)\u001FINSERT_SQL_ID:STRING(200)\u001FUPDATE_SQL_ID:STRING(200)\u001FDELETE_SQL_ID:STRING(200)\u001FSAVE_FLAG_COLUMN:STRING(200)\u001FUSE_INPUT:STRING(1)\u001FUSE_ORDER:STRING(1)\u001FKEY_ZERO_LEN:INT(10)\u001FBIZ_NAME:STRING(100)\u001FPAGE_NO:INT(10)\u001FPAGE_SIZE:INT(10)\u001FREAD_ALL:STRING(1)\u001FEXEC_TYPE:STRING(2)\u001FEXEC:STRING(1)\u001FFAIL:STRING(1)\u001FFAIL_MSG:STRING(200)\u001FEXEC_CNT:INT(1)\u001FMSG:STRING(200)\u001E" +
                    "N\u001F\u0003\u001FN\u001Fedi/co:WETZ_001S99\u001F\u001F0\u001F\u001F\u001F\u001F\u001F\u0003\u001F\u0003\u001F\u0003\u001F0\u001F\u001F\u0003\u001F\u0003\u001F\u0003\u001FB\u001F\u0003\u001F\u0003\u001F\u0003\u001F\u0003\u001F\u0003\u001E\u001E";

                Edi_MainNoXecure(payload);
            }
            catch
            {
                throw;
            }
        }

        private string Edi_Fsp_Cmd_SI4INFO_001(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                       string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                       string checkstr, string gv_auth, string ds_cond)
        {
            try
            {
                string fsp_action = "SI4INFOAction";
                string fsp_cmd = "SI4INFO_001";

                string payload = "\n" +
                    "SSV:utf-8\u001E" +
                    "WMONID=" + wmonid + "\u001E" +
                    "XTVID=" + xtvid + "\u001E" +
                    "trustedNetwork=N\u001E" +
                    "nxKeyYnW=N\u001E" +
                    "lcoalIp=" + localip + "\u001E" +
                    "astxYn=N\u001E" +
                    "_main_user_id_=\u001E" +
                    "sabun=\u001E" +
                    "ssotoken=" + ssotoken + "\u001E" +
                    "mdt_yn=" + mdt_yn + "\u001E" +
                    "mdt_firm_sym=" + mdt_firm_sym + "\u001E" +
                    "mdt_unit_firm_sym=" + mdt_unit_firm_sym + "\u001E" +
                    "mdt_firm_mgmt_no=" + mdt_firm_mgmt_no + "\u001E" +
                    "checkstr=" + checkstr + "\u001E" +
                    "fsp_action=" + fsp_action + "\u001E" +
                    "fsp_cmd=" + fsp_cmd + "\u001E" +
                    "GV_AUTH=" + gv_auth + "\u001E" +
                    "GV_PROG_ID=\u001E" +
                    "fsp_logId=all\u001E" +
                    ds_cond + "\u001E" +
                    "Dataset:fsp_ds_cmd\u001E" +
                    "_RowType_\u001FTX_NAME:STRING(100)\u001FTYPE:STRING(10)\u001FSQL_ID:STRING(200)\u001FKEY_SQL_ID:STRING(200)\u001FKEY_INCREMENT:INT(10)\u001FCALLBACK_SQL_ID:STRING(200)\u001FINSERT_SQL_ID:STRING(200)\u001FUPDATE_SQL_ID:STRING(200)\u001FDELETE_SQL_ID:STRING(200)\u001FSAVE_FLAG_COLUMN:STRING(200)\u001FUSE_INPUT:STRING(1)\u001FUSE_ORDER:STRING(1)\u001FKEY_ZERO_LEN:INT(10)\u001FBIZ_NAME:STRING(100)\u001FPAGE_NO:INT(10)\u001FPAGE_SIZE:INT(10)\u001FREAD_ALL:STRING(1)\u001FEXEC_TYPE:STRING(2)\u001FEXEC:STRING(1)\u001FFAIL:STRING(1)\u001FFAIL_MSG:STRING(200)\u001FEXEC_CNT:INT(1)\u001FMSG:STRING(200)\u001E" +
                    "\u001E";

                string mainnoxcure_HtmlDoc = Edi_MainNoXecure(payload);
                string[] parts = Tools.SSV.SsvCsvHelper.SplitSSV(mainnoxcure_HtmlDoc); // 가정: CmdEngine에서 response 저장

                string ds_Si4nFirmInfo = "Dataset:ds_Si4nFirmInfo\u001E" + parts[4] + "\u001E" + parts[5] + "\u001E";
                return ds_Si4nFirmInfo;
            }
            catch
            {
                throw;
            }
        }

        private void Edi_Fsp_Cmd_NoticeAlert(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                     string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                     string checkstr, string gv_auth)
        {
            try
            {
                string fsp_action = "COMMONAction";
                string fsp_cmd = "noticeAlert";

                string payload = "\n" +
                    "SSV:utf-8\u001E" +
                    $"WMONID={wmonid}\u001E" +
                    $"XTVID={xtvid}\u001E" +
                    "trustedNetwork=N\u001E" +
                    "nxKeyYnW=N\u001E" +
                    $"lcoalIp={localip}\u001E" +
                    "astxYn=N\u001E" +
                    "_main_user_id_=\u001E" +
                    "sabun=\u001E" +
                    $"ssotoken={ssotoken}\u001E" +
                    $"mdt_yn={mdt_yn}\u001E" +
                    $"mdt_firm_sym={mdt_firm_sym}\u001E" +
                    $"mdt_unit_firm_sym={mdt_unit_firm_sym}\u001E" +
                    $"mdt_firm_mgmt_no={mdt_firm_mgmt_no}\u001E" +
                    $"checkstr={checkstr}\u001E" +
                    $"fsp_action={fsp_action}\u001E" +
                    $"fsp_cmd={fsp_cmd}\u001E" +
                    $"GV_AUTH={gv_auth}\u001E" +
                    "GV_PROG_ID=WE::WETC_110.xfdl\u001E" +
                    "fsp_logId=all\u001E" +
                    "Dataset:ds_cond\u001E" +
                    "_RowType_\u001FCHKYN:STRING(255)\u001FFIRM_SYM:STRING(256)\u001FUNIT_FIRM_SYM:STRING(256)\u001E" +
                    $"N\u001F\u0003\u001F{mdt_firm_sym}\u001F{mdt_unit_firm_sym}\u001E\u001E" +
                    "Dataset:fsp_ds_cmd\u001E" +
                    "_RowType_\u001FTX_NAME:STRING(100)\u001FTYPE:STRING(10)\u001FSQL_ID:STRING(200)\u001FKEY_SQL_ID:STRING(200)\u001FKEY_INCREMENT:INT(10)\u001FCALLBACK_SQL_ID:STRING(200)\u001FINSERT_SQL_ID:STRING(200)\u001FUPDATE_SQL_ID:STRING(200)\u001FDELETE_SQL_ID:STRING(200)\u001FSAVE_FLAG_COLUMN:STRING(200)\u001FUSE_INPUT:STRING(1)\u001FUSE_ORDER:STRING(1)\u001FKEY_ZERO_LEN:INT(10)\u001FBIZ_NAME:STRING(100)\u001FPAGE_NO:INT(10)\u001FPAGE_SIZE:INT(10)\u001FREAD_ALL:STRING(1)\u001FEXEC_TYPE:STRING(2)\u001FEXEC:STRING(1)\u001FFAIL:STRING(1)\u001FFAIL_MSG:STRING(200)\u001FEXEC_CNT:INT(1)\u001FMSG:STRING(200)\u001E\u001E";

                Edi_MainNoXecure(payload);
            }
            catch
            {
                throw;
            }
        }

        private void Edi_Fsp_Cmd_Execute01(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                           string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                           string checkstr, string gv_auth)
        {
            try
            {
                string fsp_action = "nDefaultAction";
                string fsp_cmd = "execute";

                string payload = "\n" +
                    "SSV:utf-8\u001E" +
                    $"WMONID={wmonid}\u001E" +
                    $"XTVID={xtvid}\u001E" +
                    "trustedNetwork=N\u001E" +
                    "nxKeyYnW=N\u001E" +
                    $"lcoalIp={localip}\u001E" +
                    "astxYn=N\u001E" +
                    "_main_user_id_=\u001E" +
                    "sabun=\u001E" +
                    $"ssotoken={ssotoken}\u001E" +
                    $"mdt_yn={mdt_yn}\u001E" +
                    $"mdt_firm_sym={mdt_firm_sym}\u001E" +
                    $"mdt_unit_firm_sym={mdt_unit_firm_sym}\u001E" +
                    $"mdt_firm_mgmt_no={mdt_firm_mgmt_no}\u001E" +
                    $"checkstr={checkstr}\u001E" +
                    $"fsp_action={fsp_action}\u001E" +
                    $"fsp_cmd={fsp_cmd}\u001E" +
                    $"GV_AUTH={gv_auth}\u001E" +
                    "GV_PROG_ID=WE::WETC_110.xfdl\u001E" +
                    "fsp_logId=all\u001E" +
                    "Dataset:fsp_ds_cmd\u001E" +
                    "_RowType_\u001FTX_NAME:string(100)\u001FTYPE:string(10)\u001FSQL_ID:string(200)\u001FKEY_SQL_ID:string(200)\u001FKEY_INCREMENT:INT(10)\u001FCALLBACK_SQL_ID:STRING(200)\u001FINSERT_SQL_ID:STRING(200)\u001FUPDATE_SQL_ID:STRING(200)\u001FDELETE_SQL_ID:STRING(200)\u001FSAVE_FLAG_COLUMN:STRING(200)\u001FUSE_INPUT:STRING(1)\u001FUSE_ORDER:STRING(1)\u001FKEY_ZERO_LEN:INT(10)\u001FBIZ_NAME:STRING(100)\u001FPAGE_NO:INT(10)\u001FPAGE_SIZE:INT(10)\u001FREAD_ALL:STRING(1)\u001FEXEC_TYPE:STRING(2)\u001FEXEC:STRING(1)\u001FFAIL:STRING(1)\u001FFAIL_MSG:STRING(200)\u001FEXEC_CNT:INT(1)\u001FMSG:STRING(200)\u001E" +
                    "N\u001F\u0003\u001FN\u001Fedi/we:WETC_100C02\u001F\u001F0\u001F\u001F\u001F\u001F\u001F\u0003\u001F\u0003\u001F\u0003\u001F0\u001F\u001F\u0003\u001F\u0003\u001F\u0003\u001FB\u001F\u0003\u001F\u0003\u001F\u0003\u001F\u0003\u001F\u0003\u001E\u001E";

                Edi_MainNoXecure(payload);
            }
            catch
            {
                throw;
            }
        }

        private string Edi_Fsp_Cmd_Execute02(string wmonid, string xtvid, string localip, string ssotoken, string mdt_yn,
                                           string mdt_firm_sym, string mdt_unit_firm_sym, string mdt_firm_mgmt_no,
                                           string checkstr, string gv_auth,
                                           string docid, string prog_stat, string from_date, string to_date,
                                           string ds_Si4nFirmInfo)
        {
            try
            {
                string fsp_action = "nDefaultAction";
                string fsp_cmd = "execute";

                string payload = "\n" +
                    "SSV:utf-8\u001E" +
                    $"WMONID={wmonid}\u001E" +
                    $"XTVID={xtvid}\u001E" +
                    "trustedNetwork=N\u001E" +
                    "nxKeyYnW=N\u001E" +
                    $"lcoalIp={localip}\u001E" +
                    "astxYn=N\u001E" +
                    "_main_user_id_=\u001E" +
                    "sabun=\u001E" +
                    $"ssotoken={ssotoken}\u001E" +
                    $"mdt_yn={mdt_yn}\u001E" +
                    $"mdt_firm_sym={mdt_firm_sym}\u001E" +
                    $"mdt_unit_firm_sym={mdt_unit_firm_sym}\u001E" +
                    $"mdt_firm_mgmt_no={mdt_firm_mgmt_no}\u001E" +
                    $"checkstr={checkstr}\u001E" +
                    $"fsp_action={fsp_action}\u001E" +
                    $"fsp_cmd={fsp_cmd}\u001E" +
                    $"GV_AUTH={gv_auth}\u001E" +
                    "GV_PROG_ID=WE::WETC_110.xfdl\u001E" +
                    "fsp_logId=all\u001E" +
                    "Dataset:ds_cond\u001E" +
                    "_RowType_\u001FFIRM_SYM:STRING(8)\u001FUNIT_FIRM_SYM:STRING(3)\u001FDOCID:STRING(8)\u001FPROG_STAT:STRING(255)\u001FFROM_DATE:STRING(256)\u001FTO_DATE:STRING(256)\u001FYKIHO:STRING(256)\u001FBSLC_MGMT_NO:STRING(11)\u001E" +
                    $"N\u001F{mdt_firm_sym}\u001F{mdt_unit_firm_sym}\u001F{docid}\u001F{prog_stat}\u001F{from_date}\u001F{to_date}\u001F\u0003\u001F{mdt_firm_mgmt_no}\u001E\u001E" +
                    ds_Si4nFirmInfo + "\u001E" +
                    "Dataset:fsp_ds_cmd\u001E" +
                    "_RowType_\u001FTX_NAME:STRING(100)\u001FTYPE:STRING(10)\u001FSQL_ID:STRING(200)\u001FKEY_SQL_ID:STRING(200)\u001FKEY_INCREMENT:INT(10)\u001FCALLBACK_SQL_ID:STRING(200)\u001FINSERT_SQL_ID:STRING(200)\u001FUPDATE_SQL_ID:STRING(200)\u001FDELETE_SQL_ID:STRING(200)\u001FSAVE_FLAG_COLUMN:STRING(200)\u001FUSE_INPUT:STRING(1)\u001FUSE_ORDER:STRING(1)\u001FKEY_ZERO_LEN:INT(10)\u001FBIZ_NAME:STRING(100)\u001FPAGE_NO:INT(10)\u001FPAGE_SIZE:INT(10)\u001FREAD_ALL:STRING(1)\u001FEXEC_TYPE:STRING(2)\u001FEXEC:STRING(1)\u001FFAIL:STRING(1)\u001FFAIL_MSG:STRING(200)\u001FEXEC_CNT:INT(1)\u001FMSG:STRING(200)\u001E" +
                    "N\u001F\u0003\u001FN\u001Fedi/we:WETC_110S01\u001F\u001F0\u001F\u001F\u001F\u001F\u001F\u0003\u001F\u0003\u001F\u0003\u001F0\u001F\u001F\u0003\u001F\u0003\u001F\u0003\u001FB\u001F\u0003\u001F\u0003\u001F\u0003\u001F\u0003\u001F\u0003\u001E\u001E";

                return Edi_MainNoXecure(payload);
            }
            catch
            {
                throw;
            }
        }

        private Dictionary<string, string> GetComInfo(string htmltext)
        {
            Dictionary<string, string> returnMap = new Dictionary<string, string>();
            try
            {
                Match match = Regex.Match(htmltext, @"var gv_globalval = ""(.*?)"";", RegexOptions.Singleline);
                if (match.Success)
                {
                    string gv_globalval = match.Groups[1].Value;
                    string[] pairs = gv_globalval.Split(new string[] { "||" }, StringSplitOptions.None);

                    foreach (string pair in pairs)
                    {
                        string[] keyValue = pair.Split(new char[] { '=' }, 2);
                        if (keyValue.Length == 2)
                        {
                            string key = keyValue[0];
                            string cleanedValue = keyValue[1]
                                .Replace("\r", "")
                                .Replace("\n", "")
                                .Replace("\"", "")
                                .Replace("+", "")
                                .Trim();

                            cleanedValue = Regex.Replace(cleanedValue, @"\s+", " ");
                            returnMap[key] = cleanedValue;
                        }
                    }
                }
                return returnMap;
            }
            catch
            {
                throw;
            }
        }
    }
}

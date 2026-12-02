using Osis.DI.Con.Nhis.Common;
using System;
using System.Collections.Generic;
using Osis.DI.Con.Common;

namespace Osis.DI.Con.Nhis
{
    public partial class Login
    {
        private WorkFlow CreateWorkFlow()
        {
            return new WorkFlow(input =>
            {
                AuthManager.Reset();
                certInfo = Convert.ToString(input.GetValue("CERTINFO"));
                certPw = Convert.ToString(input.GetValue("CERTPW"));
                mdtFirmNm = Convert.ToString(input.GetValue("MDT_FIRM_NM"));
                mdtFirmMgmtNo = Convert.ToString(input.GetValue("MDT_FIRM_MGMT_NO"));
                isMdt = !string.IsNullOrWhiteSpace(mdtFirmNm) || !string.IsNullOrWhiteSpace(mdtFirmMgmtNo);

                try
                {
                    // 기존 전자서명 구현은 유지한다. 이 Work는 서명 결과만 받는다.
                    var signedMessage = new Work<string>(
                        "기존 인증서 모듈로 건강보험 EDI 로그인용 전자서명 가져오기", () =>
                    {
                        string signed;
                        GetSignData(certInfo, certPw, NhisSettings.SignData, out signed);
                        return signed;
                    }).Execute();

                    var landingPageHtml = new Work<string>(
                        "국민건강보험 EDI 메인 화면 접속 및 EDIAPPSESSIONID 쿠키 확보", () =>
                            Edi_RetrieveMain_XX()).Execute();
                    var sessionId = new Work<string>(
                        "발급받은 EDIAPPSESSIONID를 인증서 로그인 요청 경로용으로 추출", () =>
                            AuthManager.GetCookieValue("EDIAPPSESSIONID")).Execute();
                    var signedLoginResponse = new Work<string>(
                        "전자서명 signedMsg를 전송해 건강보험 EDI 사업장 로그인 수행", () =>
                            Edi_BusinessSignLOGIN_Do(sessionId, signedMessage)).Execute();
                    var ssoToken = new Work<string>(
                        "로그인 완료 후 SSO 인증 토큰(ssotoken) 쿠키 존재 확인", () =>
                            AuthManager.GetCookieValue("ssotoken")).Execute();

                    if (isMdt)
                    {
                        var businessChangePage = new Work<string>(
                            "로그인 후 수임 사업장 전환에 필요한 메인 화면 HTML 재조회", () =>
                                Edi_RetrieveMain_XX()).Execute();
                        var organizationFormFields = new Work<Dictionary<string, string>>(
                            "사업장 전환 양식의 firmSym·unitFirmSym 식별값 추출", () =>
                                Edi_GetFirmSym(businessChangePage)).Execute();
                        var organizationChanged = new Work<bool>(
                            "수임 사업장명 또는 관리번호를 사용해 실제 사업장 전환 요청", () =>
                        {
                            Edi_LoginChange(organizationFormFields["firmSym"],
                                organizationFormFields["unitFirmSym"], mdtFirmNm, mdtFirmMgmtNo);
                            return true;
                        }).Execute();
                    }

                    var sessionSaved = new Work<bool>(
                        "로그인 또는 수임처 전환 완료 후 인증 세션·HTTP 쿠키 보관", () =>
                    {
                        AuthManager.CompleteLogin(httpsTool);
                        return true;
                    }).Execute();
                    return new Result
                    {
                        appCd = input.GetValue("APPCD"), orgCd = "NHIS", svcCd = code,
                        success = true, data = sessionSaved
                    };
                }
                catch
                {
                    AuthManager.Reset();
                    throw;
                }
                finally
                {
                    certInfo = null;
                    certPw = null;
                }
            });
        }
    }
}

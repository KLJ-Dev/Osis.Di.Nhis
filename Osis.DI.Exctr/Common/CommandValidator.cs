using System;
using System.Collections.Generic;
using Osis.DI.Con;
using Osis.DI.Con.Common;

namespace Osis.DI.Exctr.Common
{
    public partial class CommandValidator
    {
        /// <summary>
        /// 1. 입력 중복 및 기본 파라미터를 검증한다.
        /// 2. 기본 정의의 이름으로 새 validatedParameters에 값을 복사한다.
        /// 3. 검증한 orgCd/svcCd로 서비스 정의를 조회한다.
        /// 4. 서비스 파라미터도 검증하여 정의된 이름으로 결과 목록에 추가한다.
        /// 5. 성공 시 data는 ParameterList, 실패 시 data는 오류 설명이다.
        /// 원본 입력과 서비스 정의는 수정하지 않으며 값 자체는 정규화하지 않는다.
        /// </summary>
        /// <param name="separator">이름 비교 시 제거할 구분자. 기본값은 _, null/빈 문자열은 제거하지 않음.</param>
        public static Result Validate(ParameterList inputParameters, string separator = "_")
        {
            Result result = new Result();
            result.success = false;
            try
            {
                if (inputParameters == null)
                    throw new ArgumentNullException("inputParameters");

                // 공용 LangTool.Normalize로 공백/지정 구분자를 제거하고 대문자로 비교한다.
                // 파라미터 값(Value)은 정규화하지 않는다.
                // 예: MDT_FIRM_NM과 mdtfirmnm을 함께 입력하면 중복이다.
                ValidateDuplicate(inputParameters, separator);
                ParameterList validatedParameters = new ParameterList();

                // 기본 파라미터가 유효해야 기관/서비스 조회를 진행한다.
                ValidateParameter(Con.Common.BaseParameters.GetParameterDefinitions(),
                    inputParameters, validatedParameters, separator);
                result.appCd = validatedParameters.GetValue("APPCD");
                result.orgCd = validatedParameters.GetValue("ORGCD");
                result.svcCd = validatedParameters.GetValue("SVCCD");

                if (string.IsNullOrWhiteSpace(result.orgCd) ||
                    Con.Api.GetOrgList(result.orgCd).Count == 0)
                    throw new ArgumentException("orgCd가 유효하지 않습니다: " + result.orgCd);
                if (string.IsNullOrWhiteSpace(result.svcCd) ||
                    Con.Api.GetSvcList(result.orgCd, result.svcCd).Count == 0)
                    throw new ArgumentException("svcCd가 유효하지 않습니다: " + result.svcCd);

                IService service = Con.Api.GetSvcInfo(result.orgCd, result.svcCd);
                if (service == null)
                    throw new InvalidOperationException("서비스 정의를 찾을 수 없습니다.");
                // 인증 필요 서비스는 LOGIN 필수 파라미터도 포함한다.
                // LOGIN 자체의 NeedLogin은 false이므로 중복 실행되지 않는다.
                ServiceAttribute serviceInfo = Con.Api.GetServiceAttribute(result.orgCd, result.svcCd);
                if (serviceInfo.NeedLogin)
                {
                    IService login = Con.Api.GetSvcInfo(result.orgCd, "LOGIN");
                    ValidateParameter(login.paramters, inputParameters,
                        validatedParameters, separator);
                }
                ValidateParameter(service.paramters, inputParameters,
                    validatedParameters, separator);

                // 전 단계 성공 시에만 완성된 목록을 반환한다.
                // 정의되지 않은 입력은 결과 목록에 포함하지 않는다.
                result.data = validatedParameters;
                result.success = true;
            }
            catch (Exception error)
            {
                result.success = false;
                result.data = error.Message;
            }
            return result;
        }

        /// <summary>
        /// 정의 이름과 입력 이름을 비교하여 값을 복사한다.
        /// 입력이 없거나 공백이면 기본값을 적용한다. 필수값이 끝내 없으면 실패한다.
        /// 선택 항목도 정의된 이름으로 포함하며, 기본값도 없으면 null/빈 값이 될 수 있다.
        /// 같은 기본 파라미터가 서비스에도 정의돼 있으면 기본 결과를 유지하되 필수 여부는 검사한다.
        /// </summary>
        private static void ValidateParameter(ParameterList definitions,
            ParameterList inputs, ParameterList validated, string separator)
        {
            if (definitions == null)
                throw new ArgumentNullException("definitions");
            HashSet<string> definitionNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (Parameter definition in definitions)
            {
                if (definition == null)
                    throw new ArgumentException("파라미터 정의에 null이 있습니다.");
                string name = Tools.Lang.LangTool.Normalize(definition.Name, Tools.Lang.LangTool.CaseMode.Upper, separator);
                if (!definitionNames.Add(name))
                    throw new ArgumentException("중복된 파라미터 정의입니다: " + definition.Name);

                Parameter existing = validated.Find(p =>
                    Tools.Lang.LangTool.Normalize(p.Name, Tools.Lang.LangTool.CaseMode.Upper, separator) == name);
                if (existing != null)
                {
                    if (definition.Required && string.IsNullOrWhiteSpace(existing.Value))
                        throw new ArgumentException("필수 파라미터가 비어 있습니다: " + definition.Name);
                    continue;
                }

                Parameter input = inputs.Find(p => Tools.Lang.LangTool.Normalize(p.Name, Tools.Lang.LangTool.CaseMode.Upper, separator) == name);
                string value = input == null ? null : input.Value;
                if (string.IsNullOrWhiteSpace(value))
                    value = definition.DefaultValue;
                if (definition.Required && string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("필수 파라미터가 누락되었거나 비어 있습니다: " + definition.Name);

                // 비교용 이름 대신 서비스에 선언된 이름을 그대로 저장한다.
                validated.Add(new Parameter(definition.Name, definition.Required,
                    definition.DefaultValue, value));
            }
        }

        private static void ValidateDuplicate(ParameterList parameters, string separator)
        {
            HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
            foreach (Parameter parameter in parameters)
            {
                if (parameter == null)
                    throw new ArgumentException("입력 파라미터에 null이 있습니다.");
                if (!names.Add(Tools.Lang.LangTool.Normalize(parameter.Name, Tools.Lang.LangTool.CaseMode.Upper, separator)))
                    throw new ArgumentException("중복되는 ParameterName이 존재합니다: " + parameter.Name);
            }
        }

    }
}

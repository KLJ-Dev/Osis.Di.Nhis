# CommandValidator 변경 내용

수정 파일: Common/CommandValidator.cs, Executer.cs

1. 입력 파라미터 이름 중복 검사
2. 기본 정의 기준 필수값 검사 및 기본값 적용 후 새 ParameterList에 복사
3. 검증된 orgCd/svcCd로 서비스 조회
4. 서비스 정의와 입력을 비교하여 정의된 이름으로 새 목록에 추가
5. 성공 시 Result.data에 ParameterList 반환, Executer가 해당 목록으로 실행

사용: CommandValidator.Validate(inputParameters, "_")
구분자 기본값은 "_"이며 null 또는 빈 문자열이면 구분자를 제거하지 않습니다.
이름 비교는 LangTool.Normalize를 사용합니다. 값 자체의 대소문자와 공백은 변경하지 않습니다.
입력값이 없거나 공백인 경우 정의의 기본값을 적용합니다.
필수값이 기본값 적용 후에도 비어 있으면 실패합니다.
정의되지 않은 입력은 결과에 포함하지 않습니다.
선택 파라미터도 정의된 이름으로 결과에 포함합니다.
기본 정의와 서비스 정의가 같은 이름을 사용하는 경우 기본 결과를 유지합니다.
원본 입력 목록과 공유 서비스 정의는 변경하지 않습니다.
실패 시 success=false, data에는 오류 설명이 들어갑니다.

확인: Exctr C# 파일 5개 구문 및 프로젝트 Compile 경로 확인.
현재 환경에 .NET Framework 빌드 도구가 없어 실제 빌드/실행 검증은 하지 못했습니다.
기존 프로젝트 참조와 Tools 의존성은 유지했습니다. 기존 솔루션에 수정 파일을 적용하세요.

추가 수정: NormalizeName 래퍼를 제거하고 Tools.Lang.LangTool.Normalize를 직접 호출합니다.
첨부된 Osis.Tools.Normalize.zip의 LangTool.cs도 적용해야 합니다. 구분자 제거 반환값 누락을 수정했습니다.

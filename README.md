# OSIS.DI.NHIS

국민건강보험공단(NHIS) EDI 연동 사례의 공개용 C# 소스입니다. 기존 코드에서 NHIS 관련 기능과 공통 실행 계층만 분리했습니다.

## 공개 범위

기존 스크래핑 엔진은 국민건강보험공단(NHIS), 국민연금공단(NPS), 근로복지공단(COMWEL), 국세청(Hometax) 등 여러 공공기관의 데이터 연동 기능을 포함하고 있습니다.

NHIS 이외의 기관별 서비스는 기존 상용 프로그램에서 사용되는 업무 로직이므로 공개하지 않습니다. 본 저장소는 NHIS 연동 기능과 실행에 필요한 공통 모듈만 분리하여 공개합니다.

## 프로젝트
- Osis.DI.Manager: WPF 서비스 호출 화면 (시작 프로젝트)
- Osis.DI.Con: NHIS 서비스 정의, Parameter / Work / WorkFlow, 인증서 선택 및 세션
- Osis.DI.Exctr: 기존 외부 호출용 명령 파싱·검증·실행 API (라이브러리)
- Osis.DI.Tools: HTTP 요청, SSV 파싱, 공통 문자열·JSON 처리 및 인증서 서명

직접 호출 서비스: LOGIN, WETC_110, WETC_111. WETC_115는 WETC_111 내부에서 사용하는 상세 조회 단계이므로 유지하되 직접 호출 목록에는 표시하지 않습니다. HAR 제작, AI 기능, 타 기관 서비스, Java Adapter, Windows Service, WSS 인증 모듈은 제외했습니다.

## 빌드 및 실행
Windows / Visual Studio 2019 / .NET Framework 4.0 Targeting Pack / C# 7.3 환경을 사용합니다.
1. `Osis.DI.Nhis.sln`을 열고 `Osis.DI.Manager`를 시작 프로젝트로 지정합니다.
2. Debug | x86 구성에서 솔루션을 빌드합니다.
3. F5를 누르면 NHIS 서비스 호출 화면이 표시됩니다.
4. 서비스를 선택하고 본인이 사용 권한을 보유한 인증서 및 입력값을 지정합니다. 실제 호출은 본인 업무 권한 범위에서만 수행합니다.

## 검증 범위 및 공개 주의
- 프로젝트 참조 경로, 서비스 등록 및 타 기관 제거를 정적으로 확인했습니다. Windows WPF/MSBuild 실행, 실제 인증 및 공단 조회는 검증하지 못했습니다.
- 원본에 포함된 BouncyCastle.Crypto.dll (1.8.9)과 Newtonsoft.Json.dll (13.0.3)은 호환성 유지용 기존 의존성입니다. 공개 전 재배포 조건 및 라이선스 고지, 보안 업데이트와 호환성 검토가 필요합니다. 기존 .NET Framework 4.0 환경 자체도 지원 종료 상태입니다.
- 인증서, 암호, 고객 데이터, 실제 HAR 및 운영 로그를 저장소에 추가하지 마십시오. 소스와 리소스의 공개 권한을 별도로 확인하십시오.

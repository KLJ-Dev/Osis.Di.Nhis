# HAR 서비스 제작

Visual Studio 2019에서 Osis.DI.Manager.csproj를 열고 F5를 누르세요. 처음 열리는 6열 선택창에서 서비스 제작 → HAR 기반 서비스 제작을 선택하세요. .NET Framework 4.0 타기팅 팩을 사용합니다.

기관 트리에서 서비스를 선택하고 서비스 수정에서 HAR와 참고 이미지를 등록하세요. 제작을 누르면 HAR 구조를 바탕으로 중앙에 WPF 초안이 나타납니다. 오른쪽에서 Dataset, Parameter, Work, WorkFlow, 서비스 및 View 경로를 검토하고 저장하세요. 처음 시험할 때는 SampleData의 합성 HAR를 사용할 수 있습니다.


## 기관별 서비스 호출 (정의 조회 시연)
서비스 호출 → 기관별 서비스 호출. 첨부 Con에서 추출한 정적 정의 목록 및 기존 로컬 초안과 합성 HAR를 읽습니다. 실제 HTTP 호출이나 인증은 하지 않습니다. ConServiceCatalog.json은 첨부 Con 버전의 스냅샷이며 자동 DLL 검색은 아닙니다. 실제 미확인 Dataset/컬럼은 미확인으로 표시합니다. Windows Visual Studio에서 다시 빌드하세요.


## 기관별 서비스 호출 입력 기능
- 인증서 툴: 기존 Osis.DI.Con.Cert.CertForm을 실행하고 getResultData()의 certInfo/certPw를 입력 행에 반영합니다. 실제 배포된 Osis.DI.Con.dll 및 종속 DLL을 Manager 실행 폴더에 배치해야 합니다. 인증서 항목이 정의된 서비스에서만 활성화합니다.
- 입력값은 별도 메모리 행에 보관하고 암호는 마스킹합니다. 저장/로그 기록하지 않습니다. 서비스 전환 시 초기화합니다.
- 서비스 실행 버튼은 필수 입력 검증까지만 수행하며 실제 HTTP 호출은 연결되지 않았습니다.
- Windows WPF 빌드/실행 미검증.


## WPF 빌드 수정
ServiceCallControl의 이름 참조는 InitializeComponent 이후 FindName으로 연결합니다. 기존 프로젝트에 복사하는 경우 ServiceCallControl.xaml의 빌드 작업은 Page, .xaml.cs는 Compile이어야 합니다. ZIP의 csproj를 함께 사용하고 bin/obj를 제거 후 다시 빌드하세요. Windows 빌드는 미검증입니다.

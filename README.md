# 🌊 OSIS.DI — Public

**공공기관의 업무 데이터를 연동하는 C# 기반 스크래핑 엔진입니다.**

상용 ERP 프로그램의 공공기관 업무 자동화 및 데이터 연동 기능을 위해 개발한 프로젝트입니다.

<br/>

## 📌 1. 프로젝트 개요

| 항목 | 내용 |
|---|---|
| 개발 언어 | C# |
| 개발 및 개선 기간 | 2024년 ~ 2026년 10월 (상용 엔진) |
| 공개용 구조 정리 | 2026년 11월 ~ 12월 |
| 프레임워크 | .NET Framework 4.0 |
| UI | WPF |
| 개발 목적 | 공공기관 업무 자동화 및 ERP 데이터 연동 |
| 공개 범위 | 전체 DI 설계 구조 및 공통 실행 모듈 (상세 업무 로직 제외 원칙) |

<br/>

## 📌 2. 사양

### 2.1. 연동 기관

| 기관 | 기관 코드 |
|---|---|
| 국민건강보험공단 | NHIS |
| 국민연금공단 | NPS |
| 근로복지공단 | COMWEL |
| 국세청 | HOMETAX |

### 2.2. 기관별 주요 서비스

| 기관 | 서비스 코드 | 기능 |
|---|---|---|
| 국민건강보험공단 (NHIS) | LOGIN | 인증서 로그인 |
| | WETC_110 | 받은문서 목록 조회 |
| | WETC_111 | 가입자 고지 상세 조회 |
| | WETC_115 | 문서별 고지 상세 조회 (개발자 전용, 독립 호출 대상 아님) |
| 국민연금공단 (NPS) | LOGIN | 로그인 |
| 근로복지공단 (COMWEL) | LOGIN | 로그인 |
| 국세청 (HOMETAX) | LOGIN | 로그인 |

위 목록은 전체 개발 서비스 중 현재 공개본에 포함된 대표 시연용 서비스 정의입니다. 
<br/>**이 외에도 다수의 기관별 업무 연동 서비스를 개발했으며, 상용 프로그램의 특성상 시연 및 아키텍처 소개를 위한 일부 서비스와 소스 코드만 공개합니다.**

공개본은 서비스 등록, 파라미터 설정 및 호출 구조를 소개하며 실제 기관 로그인 및 데이터 조회 성공을 보장하지 않습니다.

<br/>

## 📌 3. 프로젝트 구성 및 구동 방식

### 3.1. 프로젝트 구조

```mermaid
flowchart TD
    M["Osis.DI.Manager<br/>WPF 서비스 호출"]
    E["Osis.DI.Exctr<br/>외부 명령 파싱 · 검증"]
    subgraph C["Osis.DI.Con"]
        A["Con.Api"]
        N["기관별 Api<br/>NHIS · NPS · COMWEL · HOMETAX"]
        S["Service"]
        P["Parameter"]
        F["WorkFlow<br/>상세 업무 로직 비공개 대상"]
        W["Work"]
        A --> N --> S
        S --> P
        S --> F
        F -. "상용 엔진의 단위 업무 실행" .-> W
    end
    T["Osis.DI.Tools<br/>공통 통신 · 데이터 파싱 · 인증서 처리"]
    M --> A
    E --> A
    W --> T
```

Manager와 Exctr는 동일한 Con 실행 계층을 사용합니다. 기관별 서비스 정의와 공통 실행 도구를 분리하여 관리합니다.

### 3.2. 서비스 구동 방식

```mermaid
sequenceDiagram
    participant M as Manager
    participant C as Con.Api
    participant N as 기관별 Api
    participant S as Service
    participant F as WorkFlow
    participant W as Work (상용 실행 경로)
    M->>C: 기관 코드 · 서비스 코드 · Parameter
    C->>N: Reflection 기반 기관 API 호출
    N->>S: 서비스 객체 생성 및 로그인 조건 확인
    N->>F: Execute(ParameterList)
    alt 상용 엔진
        loop 단위 업무 실행
            F->>W: Execute()
            W-->>F: 처리 결과
        end
    else 상세 로직 제거 공개본
        Note over F: 비공개 안내 결과 반환
    end
    F-->>N: Result
    N-->>C: Result
    C-->>M: 결과 반환
```

위 시퀀스는 상용 실행 경로와 상세 로직을 제거한 공개본의 목표 동작을 구분합니다. 실제 기관 로그인·조회 성공은 공개본에서 보장하지 않습니다.

<br/>

## 📌 4. 공개 범위

상용 프로그램으로 개발된 프로젝트이므로 전체 DI 설계 구조를 대상으로 하되 상세 업무 로직을 제외한 일부 소스 코드만 공개하는 것을 원칙으로 합니다.

본 저장소는 아키텍처 및 서비스 실행 구조 소개를 목적으로 합니다. 
<br/>기관별 Workflow의 상세 구현은 제거되었으며, Work 및 Query 등 나머지 상세 업무 코드의 공개하지 않습니다.

<br/>

## 📜 5. 라이선스

이 프로젝트는 **Proprietary Software Notice (독점 소프트웨어)**를 적용합니다.

본 저장소는 개발 포트폴리오 및 기술적 설계 구조를 소개하기 위해 공개되며, 오픈소스 라이선스로 배포되지 않습니다.

자세한 이용 조건은 [LICENSE.md](./LICENSE.md) 파일을 확인하세요.

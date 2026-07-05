# Windows Productivity Dashboard Demo

할 일 관리, 집중 타이머, 업무 메모, CSV 내보내기를 포함한 범용 Windows 데스크톱 유틸리티 포트폴리오입니다.

특정 업종이나 기존 프로젝트 요구사항에 종속되지 않고, WinForms 기반 업무용 PC 프로그램에서 자주 필요한 화면 구성, 로컬 상태 관리, 파일 저장, 트레이 상주, 중복 실행 방지 구조를 보여주기 위한 데모입니다.

## Portfolio Summary

- 업무 범위: Windows 데스크톱 앱 설계, WinForms UI, 로컬 데이터 관리, CSV 파일 출력
- 적용 분야: 사무 자동화, 내부 업무 도구, 로컬 PC 유틸리티, 간단한 RPA 보조 도구
- 포트폴리오 상세: [PORTFOLIO.md](./PORTFOLIO.md)

## Screenshot

![Productivity Dashboard main screen](./assets/screenshots/dashboard-main.svg)

## 주요 기능

- 할 일 등록 및 완료 처리
- 우선순위별 업무 목록 표시
- 집중 시간 측정 타이머
- 업무 메모 작성 화면
- CSV 파일 내보내기
- `activity.log` 활동 로그 기록
- Mutex 기반 중복 실행 방지
- 최소화/닫기 시 시스템 트레이 숨김

## 기술 스택

- C#
- Windows Forms
- .NET Framework 4.0
- Local file I/O
- CSV export

## 실행 방법

Windows 개발 PC에서 Visual Studio 2010 이상으로 `ProductivityDashboard.sln`을 열어 실행합니다.

또는 .NET Framework 4.0 MSBuild가 설치된 환경에서 다음 명령으로 빌드합니다.

```bat
msbuild ProductivityDashboard.sln /p:Configuration=Release
```

빌드 결과는 `src\ProductivityDashboard\bin\Release\ProductivityDashboard.exe`에 생성됩니다.

## 디렉토리 구조

```text
src/ProductivityDashboard/
  ProductivityDashboard.csproj
  Program.cs
  MainForm.cs
  TaskItem.cs
  TaskStore.cs
  CsvExporter.cs
  IniConfig.cs
  Logger.cs
docs/
  app-settings.sample.ini
  user-guide.md
```

## 실서비스 확장

- JSON/SQLite 기반 영구 저장소 추가
- 검색, 필터, 태그, 마감일 기능 추가
- Windows 시작 시 자동 실행 옵션
- 설치 프로그램 제작
- 조직 내부 양식에 맞춘 CSV/Excel 출력

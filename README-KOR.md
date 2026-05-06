# Png/Svg/Pdf/Markdown 뷰어 (C# WinForms)

C# .NET 9 WinForms로 만든 가벼운 데스크톱 파일 뷰어입니다.  
PNG, JPG, SVG, BMP, GIF, PDF, Markdown 파일을 하나의 창에서 볼 수 있습니다.

**버전:** 0.2.0

## 기능

- **다중 포맷 지원** — PNG, JPG, BMP, GIF (커스텀 페인트 렌더링), SVG, PDF & Markdown (WebView2)
- **줌 & 팬** — 마우스 휠 줌, 드래그 팬, 툴바 버튼으로 줌 인/아웃/리셋 및 방향 팬
- **드래그 & 드롭** — 지원 파일을 창 어디에나 드롭 가능 (WebView2 콘텐츠 위 포함)
- **키보드 내비게이션** — PgUp/PgDn으로 스크롤
- **SVG 인터랙티브 컨트롤** — JavaScript 기반 줌/팬 (마우스 휠, 드래그 지원)
- **상태 표시줄** — 로드된 파일 경로 또는 에러 메시지 표시
- **커스텀 앱 아이콘** — 창 및 실행 파일 아이콘

## 지원 포맷

| 포맷 | 렌더러 | 확장자 |
|------|--------|--------|
| 래스터 이미지 | GDI+ (커스텀 페인트) | `.png`, `.jpg`, `.jpeg`, `.bmp`, `.gif` |
| SVG | WebView2 (HTML/JS) | `.svg` |
| PDF | WebView2 (내장 뷰어) | `.pdf` |
| Markdown | WebView2 (Markdig) | `.md`, `.markdown` |

## 요구 사항

- .NET 9 SDK
- Windows 10 이상 (SVG/PDF/Markdown 렌더링에 WebView2 런타임 필요)

## 빌드 & 실행

```bash
dotnet build
dotnet run
```

## 릴리스 빌드

```bash
dotnet build -c Release
```

## 단일 실행 파일 배포

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

## 조작법

| 입력 | 동작 |
|------|------|
| 마우스 휠 | 줌 인/아웃 (이미지 & SVG) |
| 마우스 드래그 | 팬 (이미지 & SVG) |
| PgDn | 아래로 스크롤/팬 |
| PgUp | 위로 스크롤/팬 |
| 툴바 [+] / [−] | 줌 인/아웃 |
| 툴바 Reset | 줌 및 팬 초기화 |
| 툴바 ←↑↓→ | 방향 팬 |
| 툴바 📂 Load | 파일 열기 대화상자 |
| 드래그 & 드롭 | 파일을 창에 드롭하여 로드 |

## 프로젝트 구조

```
├── assets/
│   ├── icon.ico
│   └── icon.svg
├── MainForm.cs          # 메인 윈도우 (뷰어 로직 전체)
├── Program.cs           # 진입점
├── ViewerKiro.csproj    # 프로젝트 설정
├── README.md            # 영문 README
└── README-KOR.md        # 한글 README
```

## 의존성

- [Microsoft.Web.WebView2](https://www.nuget.org/packages/Microsoft.Web.WebView2) — PDF/SVG/Markdown 렌더링
- [Markdig](https://www.nuget.org/packages/Markdig) — Markdown → HTML 변환

# CSharpCourse

C# 기초부터 게임 분석과 콘솔 엔진 제작까지 수업과 실습을 기록합니다.

## 수업 기록

날짜와 주제를 누르면 그날의 복습 노트가 열립니다. [개발 일지](./docs/개발일지.md)에서 실습 요약과 관련 자료를 함께 볼 수 있습니다.

- [2026-12-11 · 게임 AI](./docs/daily-log/261211.md)
- [2026-12-10 · 게임 수학](./docs/daily-log/261210.md)
- [2026-12-09 · 게임 데이터 분리와 명세서 작성](./docs/daily-log/261209.md)
- [2026-12-08 · 게임 카메라 기능 분석](./docs/daily-log/261208.md)
- [2026-12-07 · 콘솔 애니메이션 게임 구현](./docs/daily-log/261207.md)
- [2026-12-04 · 화면 렌더링과 콘솔 엔진의 색상·레이어](./docs/daily-log/261204.md)
- [2026-12-03 · 충돌 판정 설계와 콘솔 엔진의 컴포넌트](./docs/daily-log/261203.md)
- [2026-12-02 · 장면 흐름 설계와 콘솔 엔진의 장면 전환](./docs/daily-log/261202.md)
- [2026-12-01 · 플랫포머의 점프 판정과 콘솔 엔진 입력 처리](./docs/daily-log/261201.md)
- [2026-11-30 · 테트리스 게임 루프 분석과 콘솔 엔진의 프레임 시간](./docs/daily-log/261130.md)
- [2026-11-27 · 클래스와 자료구조·알고리즘](./docs/daily-log/261127.md)
- [2026-11-26 · 콘솔 게임 팀 실습과 GitHub 이슈·PR 연결](./docs/daily-log/261126.md)
- [2026-11-25 · GitHub 팀 협업과 콘솔 게임 기획](./docs/daily-log/261125.md)
- [2026-11-24 · GitHub PR과 충돌 해결, 생성자와 게임 루프](./docs/daily-log/261124.md)
- [2026-11-23 · 클래스와 객체, 게임 루프](./docs/daily-log/261123.md)
- [2026-11-20 · 데이터의 흐름 제어](./docs/daily-log/261120.md)
- [2026-11-19 · 웹 입문서로 배우는 C# 실행 흐름과 메서드](./docs/daily-log/261119.md)
- [2026-11-18 · C#의 실행 원리와 변수, 게임 시작 화면 만들기](./docs/daily-log/261118.md)
- [2026-11-17 · 첫 C# 콘솔 앱과 Git·GitHub](./docs/daily-log/261117.md)

## 바로가기

![바로가기](assets/navigation-banner.svg)

- [개발 일지](./docs/개발일지.md) · 날짜별 실습 요약과 관련 자료
- [문서 작성 규격](./docs/규격/README.md) · 문서 종류와 작성 방법
- [게임 개발 개념 라이브러리](./docs/게임개발개념라이브러리) · 개념 설명과 예제
- [C# 실습 코드](./src) · 날짜별 예제와 피하기 게임
- [콘솔 엔진 솔루션](./MyEngine/ConsoleEngine/standard/ConsoleEngineCoop.sln) · 엔진과 게임 프로젝트
- [PR 작업 내역](./docs/pr-log.md) · 브랜치와 PR 기록
- [셀프 코멘트](./docs/self-comment.md) · PR에 남긴 리뷰
- [구조 안내](./구조-안내.md) · 폴더 구성과 협업 방식

## 기록 추가 방법

[개발 일지의 작성 방법](./docs/개발일지.md#새-기록-추가-방법)에 따라 두 목차를 갱신합니다. 작업 브랜치에서 변경 사항을 커밋하고 푸시한 뒤 PR을 열어 직접 검토합니다.

## 실행 예시

.NET 9 SDK를 설치한 뒤 저장소 루트에서 다음 명령으로 콘솔 엔진의 [피하기 게임](./MyEngine/ConsoleEngine/standard/DodgeGame)을 실행합니다.

~~~bash
dotnet run --project MyEngine/ConsoleEngine/standard/DodgeGame/DodgeGame.csproj -c Release
~~~

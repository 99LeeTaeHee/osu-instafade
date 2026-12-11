# 변경 기록 (Changelog)

이 프로젝트의 바뀐 내용을 버전별로 적습니다.
형식은 [Keep a Changelog](https://keepachangelog.com/ko/1.1.0/), 버전 번호는 [유의적 버전(Semantic Versioning)](https://semver.org/lang/ko/)을 따릅니다.

## 버전 번호 규칙 — `주.부.수` (예: 1.2.3)
| 자리 | 올리는 때 | 예 |
|---|---|---|
| **주(MAJOR)** | 기존 사용법이나 결과물과 호환되지 않게 크게 바뀔 때 | 1.4.2 → **2**.0.0 |
| **부(MINOR)** | 새 기능·옵션이 추가될 때 (기존 사용법은 그대로) | 1.4.2 → 1.**5**.0 |
| **수(PATCH)** | 버그 수정·작은 개선 | 1.4.2 → 1.4.**3** |

문서만 바뀐 경우에는 새 릴리스를 만들지 않습니다.

## [1.2.0] - 2026-12-11
### 추가
- **언어 선택 (한국어 / English)**: 창 오른쪽 위에서 바꾸면 바로 적용되고, 다음 실행 때도 기억함
  - 처음에는 Windows 언어에 맞춰 자동으로 고름 (한국어면 한국어, 그 밖에는 영어)

### Added
- **Language selection (한국어 / English)**: switch at the top right of the window. Your choice is remembered.
  - On first launch, the language follows Windows (Korean on Korean Windows, English everywhere else)

## [1.1.1] - 2026-11-28
### 수정
- skin.ini 값 뒤에 붙은 주석(`HitCirclePrefix: default // 숫자` 등)을 osu! 와 같이 무시
  - 전에는 주석까지 이름으로 읽어, 숫자 그림이 엉뚱한 곳에 저장되고 게임에서 서클이 보이지 않을 수 있었음
- skin.ini 가 없던 스킨에 `Version: latest` 를 넣음 (빠지면 osu! 가 옛 1.0 방식으로 그림)
- 다른 스킨을 불러오거나 선택을 지우면, 앞 스킨에서 고른 서클 색이 초기화됨

## [1.1.0] - 2026-11-26
### 추가
- 새 스킨을 만든 뒤 결과 카드에서 **원본 스킨 지우기 / 그대로 두기** 선택 버튼
  - 지우기는 확인 창을 거쳐 **휴지통으로** 옮김 (휴지통에서 되살릴 수 있음)
  - osu! 스킨 폴더 안의 스킨이면 osu! 목록에서도 사라진다고 미리 알려 줌
- MIT 라이선스
- GitHub Actions 자동 빌드·테스트, 태그를 올리면 Releases 에 exe 자동 등록

## [1.0.0] - 2026-11-26
### 추가
- 첫 버전 공개
- .osk 파일 / 스킨 폴더 입력 (끌어다 놓기, 파일·폴더 선택, osu! 스킨 목록, 여러 개 한꺼번에)
- 버튼 하나로 서클 잔상 제거 → 새 `(instafade).osk` 생성 (원본은 그대로)
- 변경 전·후 타격 장면 미리보기
- 고급 설정: 숫자 표시 끄기, 서클 색 선택, 콤보 카운터 자동 복구, 히트 라이팅 끄기, 저장 위치
- 고화질(@2x)·일반 화질, 움직이는 테두리, 슬라이더 시작 원, 하위 폴더 숫자, 그림 없는 스킨, 한국어 skin.ini 대응

[1.2.0]: https://github.com/99LeeTaeHee/osu-instafade/releases/tag/v1.2.0
[1.1.1]: https://github.com/99LeeTaeHee/osu-instafade/releases/tag/v1.1.1
[1.1.0]: https://github.com/99LeeTaeHee/osu-instafade/releases/tag/v1.1.0
[1.0.0]: https://github.com/99LeeTaeHee/osu-instafade/releases/tag/v1.0.0

# MazeRoguelike (.NET 9.0)

## 실행 방법
```bash
dotnet run
```

## 주요 수정 사항
1. **방 이격 거리 최적화**: 최소 이격 거리 6칸(`MinRoomSeparation = 6`)은 유지하면서 최대 이격 거리(`MaxRoomSeparation = 14`)를 적용하여, 방과 방 사이 통로가 지나치게 길어지지 않고 밀집된 던전 구조가 생성됩니다.
2. **한글 출력 깨짐 해결**: Windows Console API(`WriteConsoleOutputW`)에서 한글 전각 문자(2칸 폭)에 `COMMON_LVB_LEADING_BYTE`와 `COMMON_LVB_TRAILING_BYTE` 속성을 정확히 매핑하고 콘솔 폭을 `116`칸으로 확장하여 우측 UI 한글이 깨지거나 잘리지 않도록 수정했습니다.

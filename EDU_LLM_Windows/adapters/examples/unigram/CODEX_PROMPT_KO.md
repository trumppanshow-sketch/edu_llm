# 독립 학습 어댑터 개발 요청 예시

아래 문구의 GPU와 백엔드 이름을 자신의 환경에 맞춰 바꿔 Codex에 전달하세요.

> 배포본에 포함된 공개 어댑터 규약과 이 폴더의 독립 예제만 읽고, [내 GPU 모델]에서 [사용할 백엔드]로 실행되는 Windows x64 학습 어댑터를 만들어 줘. 규약은 `edu-llm.compact.train.v1`이야. 표준입력으로 요청 JSON 하나를 받고, 학습 뒤 호환되는 가중치와 손실 기록을 UTF-8 JSON 하나로 표준출력에 반환해 줘. 해당 GPU를 실제로 선택했는지와 학습 전후 손실은 작은 입력으로 시험해 줘. 진단은 표준오류에 쓰고, 내가 직접 켤 수 있도록 실행 파일과 설정 예시를 줘.

## 포함된 예제 실행

`UnigramAdapter.exe`는 CPU에서 정답 토큰의 출현 빈도를 학습합니다. 임베딩과 출력 행렬을 입력 그대로 돌려주며, 반환하는 손실은 예제 모델의 교차 엔트로피입니다.

배포 폴더에 `compute-adapter` 폴더를 만든 뒤 이 예제의 실행 파일을 복사하세요. `backend.example.json`도 그 폴더에 복사하고 복사본의 이름을 `adapter.json`으로 바꾸세요. 실습 프로그램을 다시 열면 계산 장치 선택 목록에 예제가 나타납니다. 설정 파일을 예제 폴더에 둔 상태에서는 어댑터가 등록되지 않습니다.

예제를 직접 빌드하려면 Windows PowerShell에서 이 예제 폴더를 열고 다음 명령을 실행하세요.

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /platform:x64 /optimize+ /debug- /r:System.Web.Extensions.dll /out:UnigramAdapter.exe UnigramAdapter.cs
```

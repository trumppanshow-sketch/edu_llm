# EDU LLM (Windows x64)

Windows x64 환경에서 LLM(빠른 실습 모델 및 D6 체크포인트)의 학습과 추론 과정을 직접 실행하고 비교·시각화할 수 있는 교육용 로컬 실습 스튜디오입니다.

> [!NOTE]
> **저장소 파일 구성 안내**  
> GitHub의 단일 파일 용량 제한(100 MB)으로 인해 대용량 바이너리(`*.zip`, `*.dll`, `*.weights`)는 [`.gitignore`](.gitignore)에 의해 이 저장소에서 제외되어 있습니다.  
> 프로그램을 실제로 실행하려면 배포용 전체 압축 파일(`EDU_LLM_Windows_x64.zip`)을 내려받아 쓰기 가능한 폴더에 압축을 해제해 사용하세요. (`EduLLM.exe`, `torch_cpu.dll`, `torch_cuda.dll`, `models/base/d6/0.weights` 등이 필요합니다.)

---

## 목차

1. [빠른 시작](#1-빠른-시작)
2. [첫 실습 따라하기](#2-첫-실습-따라하기)
3. [지원 연산 장치 및 CPU 실행 모드](#3-지원-연산-장치-및-cpu-실행-모드)
4. [실습 단계 및 폴더 구조](#4-실습-단계-및-폴더-구조)
5. [로컬 HTTP API 및 외부 학습 어댑터](#5-로컬-http-api-및-외부-학습-어댑터)
6. [문제 해결](#6-문제-해결)
7. [라이선스](#7-라이선스)

---

## 1. 빠른 시작

1. 배포 압축 파일(`EDU_LLM_Windows_x64.zip`)을 **내 문서** 등 쓰기 권한이 있는 폴더에 **모두 압축 풀기**로 해제합니다.
2. 아래 두 가지 방법 중 하나로 실행합니다.

### 방법 A. 바로실행 스크립트 사용 (권장)
- 최상위 폴더의 [`EDU_LLM_바로실행.cmd`](EDU_LLM_바로실행.cmd)를 더블클릭합니다.
- 이미 동일한 실행 파일(`EDU_LLM_Windows\EduLLM.exe`)의 서버(`edu-llm-studio`)가 정상 동작 중이면 해당 브라우저 주소를 다시 열어 주고, 실행 중이 아니면 새 서버를 시작합니다.

### 방법 B. 실행 파일 직접 실행
- `EDU_LLM_Windows\EduLLM.exe`를 더블클릭합니다. (같은 폴더의 DLL 파일과 `models` 폴더를 함께 보관해야 합니다.)
- 브라우저가 자동으로 열리지 않으면 주소창에 **`http://127.0.0.1:8800`** 을 입력해 접속합니다.
- 다른 포트로 실행하려면 PowerShell에서 `VIZ_PORT` 환경변수를 지정한 뒤 실행하세요:

```powershell
cd EDU_LLM_Windows
$env:VIZ_PORT = '8810'
.\EduLLM.exe
```

---

## 2. 첫 실습 따라하기

1. 실습실 화면에서 **‘한 문장’**(`sentence`) 단계를 선택합니다.
2. 학습 문장에 아래 예시 문장을 입력해 학습시킵니다.
   ```text
   등대지기 윤아는 빨간 열쇠를 서랍에 넣었다.
   ```
3. 질문 입력창에 아래 문장을 입력해 **학습 전후 모델 응답이 어떻게 달라지는지** 비교합니다.
   ```text
   등대지기 윤아는 빨간 열쇠를
   ```

---

## 3. 지원 연산 장치 및 CPU 실행 모드

- **CPU**: 기본 실습과 일반 PC(AMD·Intel GPU 또는 내장 그래픽 포함)에서는 별도 GPU 없이 CPU 경로로 실습할 수 있습니다.
- **NVIDIA CUDA (내장 지원)**:
  - 지원 목표: GeForce RTX 30·40·50 시리즈 (`RTX 3060` ~ `RTX 5090` 범위)
  - 실기 검증 환경: `RTX 3090` (호환되는 NVIDIA 드라이버 필요)
  - EDU LLM은 시작 시 GPU에서 작은 행렬 곱셈을 직접 실행해 정상 동작 여부를 확인합니다. 수업 화면에서 선택한 모델과 장치의 사용 가능 여부를 확인할 수 있습니다.
- **CPU 모드로 강제 실행하기**:
  1. 브라우저 탭만 닫으면 백그라운드 서버가 계속 실행될 수 있으므로, 먼저 실행 중인 **EDU LLM 서버 콘솔 창을 완전히 닫습니다**.
  2. [`EDU_LLM_Windows/CPU로_실행.cmd`](EDU_LLM_Windows/CPU로_실행.cmd)를 더블클릭합니다. (`CUDA_VISIBLE_DEVICES=-1` 설정으로 CPU만 사용합니다.)

---

## 4. 실습 단계 및 폴더 구조

### 실습 6단계 (`stage`)
- `sentence`: 한 문장
- `book`: 책
- `web`: 웹 문서
- `dialogue`: 대화
- `tool`: 도구
- `skill`: 스킬 (`tool`과 `skill`에서 모델이 제안한 행동을 실행하려면 별도의 실행 요청이 필요합니다.)

### 주요 파일 및 폴더 구조

```text
.
├── .gitignore
├── README.md
├── EDU_LLM_바로실행.cmd                  # 실행 상태 확인 후 브라우저 열기 / 서버 시작
└── EDU_LLM_Windows/
    ├── EduLLM.exe                        # 메인 실행 파일
    ├── CPU로_실행.cmd                    # CUDA 비활성화 후 CPU 모드로 실행
    ├── 시작안내.txt                      # Windows 배포판 기본 시작 안내
    ├── .lesson-data/                     # 실습 학습 내용 및 체크포인트 저장 폴더
    ├── logs/                             # 고급 분석에서 확인 가능한 과거 학습 로그 예제
    │   ├── base_train.log
    │   ├── d10_train.log
    │   └── smoke.log
    ├── models/base/d6/
    │   ├── 0.json                        # D6 모델 설정 및 BPE 토크나이저
    │   └── (0.weights)                   # D6 초기 가중치 (대용량으로 Git 제외, 배포 ZIP에 포함)
    └── adapters/
        ├── 연결가이드.md                 # 로컬 HTTP API 및 외부 학습 어댑터 규격
        └── examples/unigram/             # C# 기반 외부 어댑터 예제
            ├── UnigramAdapter.cs
            ├── UnigramAdapter.exe
            ├── backend.example.json
            └── CODEX_PROMPT_KO.md
```

---

## 5. 로컬 HTTP API 및 외부 학습 어댑터

다른 프로그램이나 언어에서 실습실을 제어하거나, 빠른 실습 모델(`practice`)의 학습 연산을 외부 장치(어댑터 `.exe`)로 연결할 수 있습니다. 자세한 규격, Python 예제 코드, D6 체크포인트 바이너리 레이아웃(`EDULLM1`)은 [`EDU_LLM_Windows/adapters/연결가이드.md`](EDU_LLM_Windows/adapters/연결가이드.md)를 참고하세요.

### 로컬 HTTP API 주요 엔드포인트 (`http://127.0.0.1:8800`)

| 기능 | 메서드 및 경로 | 비고 |
| --- | --- | --- |
| 서버 상태 확인 | `GET /api/health` | `app` (`edu-llm-studio`), `api_version` 반환 |
| 모델 목록 조회 | `GET /api/lesson/models` | `models[].id` 확인 |
| 장치 목록 조회 | `GET /api/lesson/devices` | `devices[].id`, `available` 확인 |
| 수업 상태 조회 | `GET /api/lesson/state` | 최신 `revision`, `history`, `busy`, `job_id` |
| 학습 요청 | `POST /api/lesson/train` | HTTP `202` 및 `job_id` 반환 |
| 학습 진행/결과 확인 | `GET /api/lesson/job?id=<job_id>` | `queued` → `running` → `done` / `failed` |
| 학습 전후 답변 비교 | `POST /api/lesson/ask` | `before.text`, `after.text` 반환 |

### 외부 학습 어댑터 연결 요약 (선택 사항)
1. `EDU_LLM_Windows` 폴더(`EduLLM.exe` 옆)에 `compute-adapter` 폴더를 만듭니다.
2. 어댑터 실행 파일(`.exe`)과 설정 파일 `adapter.json`을 `compute-adapter` 폴더에 넣습니다.
   ```json
   {"name":"내 실습 장치","executable":"adapter.exe"}
   ```
   - 동봉된 예제를 시험하려면 `adapters/examples/unigram/UnigramAdapter.exe`와 `backend.example.json`(복사 후 `adapter.json`으로 이름 변경)을 `compute-adapter/`로 복사하세요.
   - 예제를 직접 빌드할 경우 ([`CODEX_PROMPT_KO.md`](EDU_LLM_Windows/adapters/examples/unigram/CODEX_PROMPT_KO.md) 참고):
     ```powershell
     & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /platform:x64 /optimize+ /debug- /r:System.Web.Extensions.dll /out:UnigramAdapter.exe UnigramAdapter.cs
     ```
3. PowerShell에서 아래 명령으로 어댑터 연결을 점검합니다(종료 코드 `0`이면 성공).
   ```powershell
   .\EduLLM.exe --check-adapter
   ```
4. EDU LLM을 다시 실행한 뒤 빠른 실습 모델의 장치 목록에서 등록한 외부 장치를 선택합니다. (어댑터는 빠른 실습 모델의 6단계 학습에 적용되며, D6 체크포인트 연산은 내장 CPU 또는 호환 NVIDIA CUDA를 사용합니다.)

---

## 6. 문제 해결

- **`실행 파일 또는 필수 DLL을 찾을 수 없습니다` 오류가 날 때**  
  `EDU_LLM_바로실행.cmd`는 `EDU_LLM_Windows` 폴더 내 `EduLLM.exe`, `torch_cpu.dll`, `torch_cuda.dll`의 존재를 확인합니다. 배포 ZIP 파일 전체를 같은 경로에 다시 압축 해제하세요.
- **포트 충돌이 발생할 때**  
  기본 포트(`8800`)를 다른 프로그램이 사용 중이면 `$env:VIZ_PORT = '8810'`처럼 포트를 변경한 후 `EduLLM.exe`를 실행하거나 `EDU_LLM_바로실행.cmd`를 사용하세요.
- **GPU 실행에 문제가 있을 때**  
  서버 창을 닫은 뒤 [`CPU로_실행.cmd`](EDU_LLM_Windows/CPU로_실행.cmd)로 CPU 모드에서 정상 동작하는지 먼저 확인하세요.

---

## 7. 라이선스

- 본 프로젝트는 MIT License([`LICENSE`](EDU_LLM_Windows/LICENSE), [`LICENSE-Edu-LLM.txt`](EDU_LLM_Windows/LICENSE-Edu-LLM.txt))를 따릅니다.
- 포함된 LibTorch 관련 라이선스 및 고지 사항은 [`LibTorch-LICENSE.txt`](EDU_LLM_Windows/LibTorch-LICENSE.txt) 및 [`LibTorch-NOTICE.txt`](EDU_LLM_Windows/LibTorch-NOTICE.txt)를 확인하세요.

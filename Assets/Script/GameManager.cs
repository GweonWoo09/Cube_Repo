using System.Collections;
using UnityEngine;
using UnityEngine.UI; // UI 사용을 위해 필수

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    public Text infoText;    // 3..2..1 및 GG 표시용
    public Text timerText;   // 남은 시간 표시용

    [Header("Game Settings")]
    public GameObject cubePrefab; // 스폰할 큐브 프리팹
    public float gameTime = 10f; // 게임 진행 시간

    private bool isGameActive = false;

    // Unity 생명주기: Start에서 메인 코루틴을 시작합니다.
    void Start()
    {
        StartCoroutine(GameFlowRoutine());
    }

    // 전체 게임의 흐름을 관장하는 메인 코루틴
    IEnumerator GameFlowRoutine()
    {
        // 1. 카운트다운 단계
        infoText.gameObject.SetActive(true);
        timerText.text = "";

        int count = 3;
        while (count > 0)
        {
            infoText.text = count.ToString();
            // 1초 대기 (Update가 아닌 코루틴의 지연 처리)
            yield return new WaitForSeconds(1f);
            count--;
        }

        infoText.text = "GO!";
        yield return new WaitForSeconds(0.5f);
        infoText.gameObject.SetActive(false);

        // 2. 게임 시작 (스폰과 타이머 동시 실행)
        isGameActive = true;

        // 두 개의 코루틴을 병렬로 실행합니다.
        StartCoroutine(SpawnCubeRoutine());
        yield return StartCoroutine(TimerRoutine());
        // yield return StartCoroutine(...)은 해당 코루틴(Timer)이 끝날 때까지 여기서 대기합니다.

        // 3. 게임 종료
        isGameActive = false; // 스폰 코루틴 종료를 위한 플래그
        infoText.text = "GG";
        infoText.gameObject.SetActive(true);
    }

    // 0.5초마다 큐브를 스폰하는 코루틴
    IEnumerator SpawnCubeRoutine()
    {
        while (isGameActive)
        {
            SpawnCube();
            // 0.5초 대기 (반복 처리를 Update 없이 수행)
            yield return new WaitForSeconds(0.5f);
        }
    }

    // 시간을 재고 UI를 갱신하는 코루틴
    IEnumerator TimerRoutine()
    {
        float remainingTime = gameTime;

        while (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime; // 프레임 간 시간 차감

            // 0보다 작아지면 0으로 고정
            if (remainingTime < 0) remainingTime = 0;

            timerText.text = $"Time: {remainingTime:F2}"; // 소수점 2자리 표시

            yield return null; // 한 프레임 대기 (Update와 같은 효과를 내지만 코루틴 내부에서 제어)
        }
    }

    void SpawnCube()
    {
        // x좌표 0~10, z좌표 0~10 랜덤 생성
        float randomX = Random.Range(0f, 10f);
        float randomZ = Random.Range(0f, 10f);

        // 2D 뷰처럼 보이게 Y는 0으로 고정하거나, 3D 공간이면 플레이어 근처로 설정
        Vector3 spawnPos = new Vector3(randomX, 0, randomZ);

        Instantiate(cubePrefab, spawnPos, Quaternion.identity);
    }
}
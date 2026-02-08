using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템 네임스페이스 추가

public class PlayerController : MonoBehaviour
{
    public float speed = 5.0f;
    private Vector2 moveInput; // 이동 값을 저장할 변수

    void Update()
    {
        // 최신 방식의 키보드 입력 체크
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float hor = 0;
        float ver = 0;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) ver = 1;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) ver = -1;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) hor = -1;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) hor = 1;

        Vector3 dir = new Vector3(hor, 0, ver);
        transform.Translate(dir.normalized * speed * Time.deltaTime);
    }
}
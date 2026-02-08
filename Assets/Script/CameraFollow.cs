using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // 플레이어 Transform
    public Vector3 offset = new Vector3(0, 20, 0); // 카메라와 플레이어 간 거리
    public float smoothSpeed = 0.125f;

    // 모든 오브젝트의 Update가 끝난 후 호출됨 (추적 로직에 적합)
    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        // Lerp를 사용하여 부드럽게 이동
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
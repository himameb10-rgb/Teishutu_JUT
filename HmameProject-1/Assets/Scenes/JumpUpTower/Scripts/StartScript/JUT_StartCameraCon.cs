using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class JUT_StartCameraCon : MonoBehaviour
{
    [SerializeField] float roteSpeed;
    [SerializeField] float upSpeed;
    [SerializeField] float width;

    private Vector3 startPosition;
    Vector3 targetPosition;

    Vector3 looktarget;

    float Elapsedtime;

    private void Start()
    {
        startPosition = transform.position;
        looktarget = Vector3.zero;
        Elapsedtime = 0;
    }

    private void Update()
    {
        Elapsedtime += Time.deltaTime;

        float offset = Mathf.PI * 1.5f;
        float newX = Mathf.Cos(Elapsedtime * roteSpeed / 3 + offset) * width;
        float newZ = Mathf.Sin(Elapsedtime * roteSpeed / 3 + offset) * width;
        float newY = Elapsedtime * upSpeed;
        targetPosition = startPosition + new Vector3(newX, newY, newZ);

        transform.position = targetPosition;

        looktarget.y = Elapsedtime * upSpeed;

        // 常に塔の方向を向く
        transform.LookAt(looktarget);
    }
}

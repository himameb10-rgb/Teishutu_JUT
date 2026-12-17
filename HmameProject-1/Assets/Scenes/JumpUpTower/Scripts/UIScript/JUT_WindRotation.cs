using UnityEngine;

public class JUT_WindRotation : MonoBehaviour
{
    [SerializeField] Camera _camera;
    [SerializeField] JUT_Wind _wind;

    void Update()
    {
        // カメラ基準に変換
        Vector3 camForward = _camera.transform.forward;
        Vector3 camRight = _camera.transform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 cameraBasedWind = camForward * -_wind.windVec.z + camRight * _wind.windVec.x;

        // 2Dの角度に変換（上向きが0度）
        float angle = Mathf.Atan2(cameraBasedWind.x, cameraBasedWind.z) * Mathf.Rad2Deg - 90;

        // UIを回転
        this.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}

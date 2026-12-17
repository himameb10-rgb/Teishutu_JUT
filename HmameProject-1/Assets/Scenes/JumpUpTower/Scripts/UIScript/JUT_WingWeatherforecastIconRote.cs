using UnityEngine;

public class JUT_WingWeatherforecastIconRote : MonoBehaviour
{
    GameObject _camera;
    public Vector3 nextWindVec;

    private void Start()
    {
        _camera = GameObject.FindWithTag("MainCamera");
    }

    void Update()
    {
        // カメラ基準に変換
        Vector3 camForward = _camera.transform.forward;
        Vector3 camRight = _camera.transform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 cameraBasedWind = camForward * -nextWindVec.z + camRight * nextWindVec.x;

        // 2Dの角度に変換（上向きが0度）
        float angle = Mathf.Atan2(cameraBasedWind.x, cameraBasedWind.z) * Mathf.Rad2Deg - 90;

        // UIを回転
        this.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}

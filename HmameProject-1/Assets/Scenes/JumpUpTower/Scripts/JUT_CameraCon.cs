using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JUT_CameraCon : MonoBehaviour
{
    [SerializeField] GameObject target;        // 追いかける対象（プレイヤー）
    [SerializeField] Vector3 offset = new Vector3(0, 2, -5); // プレイヤーからの距離
    [SerializeField] float sensitivity = 3f;  // マウス感度

    float currentX = 0f;
    float currentY = 0f;
    [SerializeField] float yMin = -20f;       // 下を向ける制限
    [SerializeField] float yMax = 80f;        // 上を向ける制限

    [Header("カメラ埋まり防止")]
    [SerializeField] LayerMask collisionLayers;  // 判定するレイヤー
    [SerializeField] float collisionRadius = 0.3f; // SphereCastの半径

    void Start()
    {
        // マウスカーソルを画面中央に固定して消す
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate() // カメラ移動はUpdateより後のLateUpdateが基本
    {
        if (!target) return;

        // マウスの入力を取得
        currentX += Input.GetAxis("Mouse X") * sensitivity;
        currentY -= Input.GetAxis("Mouse Y") * sensitivity;

        // 上下の回転角度を制限（ひっくり返らないように）
        currentY = Mathf.Clamp(currentY, yMin, yMax);

        // 回転の計算
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        // 位置の計算（ターゲットの位置 ＋ 回転したオフセット）
        Vector3 desiredPosition = target.transform.position + rotation * offset;

        // ターゲットから本来位置までの間に障害物があるか検知
        Vector3 origin = target.transform.position + Vector3.up * 1.5f;
        Vector3 direction = desiredPosition - origin;
        float distance = direction.magnitude;

        if (Physics.SphereCast(origin, collisionRadius, direction.normalized, out RaycastHit hit, distance, collisionLayers))
        {
            // 障害物に当たったらその手前にカメラを置く
            transform.position = origin + direction.normalized * hit.distance;
        }
        else
        {
            transform.position = desiredPosition;
        }

        // 常にターゲットの方向を向く
        transform.LookAt(target.transform.position + Vector3.up * 1.5f);
    }
}

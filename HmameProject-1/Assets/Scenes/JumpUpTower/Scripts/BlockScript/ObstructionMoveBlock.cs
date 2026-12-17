using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstructionMoveBlock : MonoBehaviour
{
    Rigidbody _rb;
    [SerializeField] float speed = 2.0f;
    [SerializeField] float width = 3.0f;
    private Vector3 startLocalPosition;
    Vector3 targetWorldPosition;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        startLocalPosition = transform.localPosition;
    }

    void FixedUpdate()
    {
        // 2. 次の移動先を計算
        float newZ = Mathf.Sin(Time.time * speed) * width;
        Vector3 targetLocalPosition = startLocalPosition + new Vector3(0, 0, newZ);

        if (transform.parent != null)
        {
            targetWorldPosition = transform.parent.TransformPoint(targetLocalPosition);
        }
        else
        {
            targetWorldPosition = targetLocalPosition;
        }

        // 4. 床を動かす
        _rb.MovePosition(targetWorldPosition);               
    }
}

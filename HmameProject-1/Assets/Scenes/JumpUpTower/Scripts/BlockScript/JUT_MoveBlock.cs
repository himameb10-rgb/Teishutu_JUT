using TMPro;
using UnityEngine;

public class JUT_MoveBlock : MonoBehaviour
{
    enum mode
    {
        xmove,
        zmove,
        ymove,
        xz_rightaround,
        xz_leftaroung,
        xy_uparound,
        xy_downaround,
        yz_rightaround,
        yz_leftaroudnd,
    }
    
    [SerializeField] mode thismode;

    Rigidbody _rb;

    [SerializeField] float speed;
    [SerializeField] float width;

    private Vector3 startLocalPosition;
    Vector3 targetLocalPosition;
    Vector3 targetWorldPosition;

    public Vector3 currentVelocity { get; private set; }
    private Vector3 _prevTargetPosition;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        startLocalPosition = transform.localPosition;
        //_prevPosition = _rb.position;
        _prevTargetPosition = transform.position;
    }

    private void FixedUpdate()
    {
        // 1. 移動前の位置を記録
        Vector3 prePos = _rb.position;

        // 2. 次の移動先を計算
        if (thismode == mode.xmove) Xmove();
        else if (thismode == mode.zmove) Zmove();
        else if (thismode == mode.ymove) Ymove();
        else if (thismode == mode.xz_rightaround) XZ_RightAround();
        else if (thismode == mode.xz_leftaroung) XZ_LeftAround();
        else if (thismode == mode.xy_uparound) XY_UpAround();
        else if (thismode == mode.xy_downaround) XY_DownAround();
        else if (thismode == mode.yz_rightaround) YZ_RightAround();
        else if (thismode == mode.yz_leftaroudnd) YZ_LeftAround();

        if (transform.parent != null)
        {
            targetWorldPosition = transform.parent.TransformPoint(targetLocalPosition);
        }
        else
        {
            targetWorldPosition = targetLocalPosition;
        }

        currentVelocity = GetAnalyticalVelocity();

        _rb.MovePosition(targetWorldPosition);
        _prevTargetPosition = targetWorldPosition;
    }

    private Vector3 GetAnalyticalVelocity()
    {
        float t = Time.time;
        float s = speed;
        float w = width;
        float cos = Mathf.Cos(t * s) * s * w;  // sin(t*s)*wの微分
        float sin = Mathf.Sin(t * s) * s * w;  // cos(t*s)*wの微分（マイナス）

        Vector3 localVelocity;
        switch (thismode)
        {
            case mode.xmove:          localVelocity = new Vector3(cos, 0, 0); break;
            case mode.zmove:          localVelocity = new Vector3(0, 0, cos); break;
            case mode.ymove:          localVelocity = new Vector3(0, 0, 0); break; // y無視
            case mode.xz_rightaround: localVelocity = new Vector3(cos, 0, -sin); break;
            case mode.xz_leftaroung:  localVelocity = new Vector3(-sin, 0, cos); break;
            case mode.xy_uparound:    localVelocity = new Vector3(cos, 0, 0); break; // y無視
            case mode.xy_downaround:  localVelocity = new Vector3(-sin, 0, 0); break; // y無視
            case mode.yz_rightaround: localVelocity = new Vector3(0, 0, -sin); break; // y無視
            case mode.yz_leftaroudnd: localVelocity = new Vector3(0, 0, cos); break; // y無視
            default:                  localVelocity = Vector3.zero; break;
        }

        // ローカル → ワールド座標に変換（位置オフセットなしの方向・速度のみ変換）
        Vector3 worldVelocity = transform.TransformDirection(localVelocity);
        return new Vector3(worldVelocity.x, 0, worldVelocity.z);
    }

    private void Xmove()
    {
        float newX = Mathf.Sin(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(newX, 0, 0);
    }

    private void Zmove()
    {
        float newZ = Mathf.Sin(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(0, 0, newZ);
    }

    private void Ymove()
    {
        float newY = Mathf.Sin(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(0, newY, 0);
    }

    private void XZ_RightAround()
    {        
        float newX = Mathf.Sin(Time.time * speed) * width;
        float newZ = Mathf.Cos(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(newX, 0, newZ);
    }

    private void XZ_LeftAround()
    {
        float newX = Mathf.Cos(Time.time * speed) * width;
        float newZ = Mathf.Sin(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(newX, 0, newZ);
    }

    private void XY_UpAround()
    {
        float newX = Mathf.Sin(Time.time * speed) * width;
        float newY = Mathf.Cos(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(newX, newY, 0);
    }

    private void XY_DownAround()
    {
        float newX = Mathf.Cos(Time.time * speed) * width;
        float newY = Mathf.Sin(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(newX, newY, 0);
    }

    private void YZ_RightAround()
    {
        float newY = Mathf.Sin(Time.time * speed) * width;
        float newZ = Mathf.Cos(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(0, newY, newZ);
    }

    private void YZ_LeftAround()
    {
        float newY = Mathf.Cos(Time.time * speed) * width;
        float newZ = Mathf.Sin(Time.time * speed) * width;
        targetLocalPosition = startLocalPosition + new Vector3(0, newY, newZ);
    }
}

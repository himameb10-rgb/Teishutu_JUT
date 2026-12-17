using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class JUT_PlayerCon : MonoBehaviour
{
    //UnityEventの宣言
    [SerializeField] UnityEvent _walking;    //歩き時の処理を入れる
    [SerializeField] UnityEvent _running;   //走り時の処理を入れる
    [SerializeField] UnityEvent _idling;    //待機時の処理を入れる
    [SerializeField] UnityEvent _landing;   //着地時の処理を入れる
    [SerializeField] UnityEvent _jumping;   //ジャンプ時の処理を入れる
    [SerializeField] UnityEvent _falling;   //落下時の処理を入れる

    //コンポーネントの宣言
    [SerializeField] Rigidbody _rb;     // Rigidbodyのコンポーネント
    [SerializeField] Animator _anim;    // Animatorのコンポーネント
    [SerializeField] AudioSource _Footsteps;    //AudioSourceのコンポーネント(足音用)
    [SerializeField] JUT_Weather _weather;
    [SerializeField] JUT_Wind _wind;
    JUT_MoveBlock _currentblockCom;
    JUT_BlockSound _currentBlockSound;    //立っているブロックの足音

    //ゲームオブジェクトの宣言
    [SerializeField] Camera _camera;
    
    //キャラクターステータスの宣言
    [SerializeField] float moveSpeed;   //移動速度
    [SerializeField] float jumpPower;   //ジャンプの強さ

    //スクリプトで使う変数
    public Vector3 moveVec;  //キャラクターの移動方向
    public Vector3 velocity; //実際の移動方向（強度込み）  
    float targetSpeed;  //走り、歩きを加味した速度
    [SerializeField] float DecelerationSpeed;    //雨の日の減速度
    float decel;
    Vector3 floorVel;   //プレイヤーが乗っているブロックの速度
    Vector3 oldfloorVel;    //前フレームのブロックの速度
    public bool isGround;  //キャラクターがゲームプレイとして地面から離れているかのフラグ(trueで地面にいる）
    public bool isOnAir; //処理として空中にいるかどうか
    public float airTime;  //処理として空中にいる時間
    public bool isJumping; //ジャンプして空中にいる場合はtrue,落下などで空中にいる場合はfalse

    bool blowing;   //風が吹いているか
    Vector3 windDir;    //方向だけ受け取る
    Vector3 wind;   //方向とスピードをかけて移動の計算に使う
    
    private void Start()
    {
        oldfloorVel = Vector3.zero;

        isGround = false;
        isOnAir = false;
        isJumping = false;
        blowing = false;

        _anim.SetFloat("Speed", 0f);
    }

    private void Update()
    {
        if(isOnAir) OnAirProcess();

        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            _jumping.Invoke();
        }

        if (_rb.linearVelocity.y < -0.01f && !isGround)
        {
            if (isJumping)
            {
                _anim.SetTrigger("Fall");
            }
            else
            {
                _anim.Play("HumanM@Fall01");
            }

            _falling.Invoke();
        }

        _rb.angularVelocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        // 入力の取得
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // カメラの向きを基準にした移動方向の計算
        Vector3 cameraForward = Vector3.Scale(_camera.transform.forward, new Vector3(1, 0, 1)).normalized;
        moveVec = (cameraForward * vertical + _camera.transform.right * horizontal);

        // 今乗っている床の速度を取得
        floorVel = (_currentblockCom != null) ? _currentblockCom.currentVelocity : Vector3.zero;
        decel = (_currentblockCom == null) ? DecelerationSpeed * 0.1f : DecelerationSpeed;

        if (moveVec.magnitude > 0.1f)
        {
            moveVec = moveVec.normalized;
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetMouseButton((int)MouseButton.Right))
            {
                _running.Invoke();
            }
            else
            {
                _walking.Invoke();
            }
        }
        else
        {
            // 停止処理
            if (_weather.isRainy)
            {                
                // 床に対するプレイヤーの相対速度だけを減速させる
                Vector3 horizontalVelocity = new Vector3(_rb.linearVelocity.x, 0, _rb.linearVelocity.z);
                Vector3 relativeVelocity = horizontalVelocity - floorVel - wind; // ローカル速度

                if (relativeVelocity.magnitude > 0.01f)
                {
                    // 相対速度だけLerpで減速（床の動きはfloorVelで別途保証）
                    Vector3 newRelativeVel = Vector3.Lerp(relativeVelocity, Vector3.zero, decel * Time.fixedDeltaTime);

                    // 床速度 + 減速中の相対速度 を合成
                    _rb.linearVelocity = floorVel + newRelativeVel + wind + Vector3.up * _rb.linearVelocity.y;
                }
                else
                {
                    // ほぼ停止したら床の速度に同期
                    _rb.linearVelocity = floorVel + wind + Vector3.up * _rb.linearVelocity.y;
                }
            }
            else
            {
                // 晴天時：即座に停止
                _rb.linearVelocity = floorVel + wind + Vector3.up * _rb.linearVelocity.y;
            }

            _anim.SetFloat("Speed", 0f);

            _idling.Invoke();
        }

        // oldfloorVelを常に更新（天気に関係なく）
        oldfloorVel = floorVel;
    }

    public void Move(bool running)
    {
        // 1. 基本のターゲット速度設定
        targetSpeed = running ? moveSpeed * 2 : moveSpeed;
        _anim.SetFloat("Speed", running ? 1f : 0.5f);

        velocity = (moveVec * targetSpeed) + floorVel;
        velocity.y = _rb.linearVelocity.y;
        _rb.linearVelocity = velocity;

        if (blowing)
        {
            _rb.linearVelocity += wind;
        }

        if (moveVec != Vector3.zero) transform.forward = moveVec;
        MoveAudio(running);
    }

    public void Jump()
    {
        _rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);

        isJumping = true;
        isGround = false;
    }

    private void OnAirProcess()
    {
        airTime += Time.deltaTime;

        if(airTime > 0.15f)
        {
            isOnAir = false;
            isGround = false;
        }
    }

    private void MoveAudio(bool running)
    {
        if(_currentBlockSound != null)
        {
            _Footsteps.generator = _currentBlockSound._footstepSound;
        }
    }

    public void PlayFootsteps()
    {
        _Footsteps.Play();
    }

    public void Wind(Vector3 windVec, float windspeed)
    {
        if (windVec == Vector3.zero)
        {
            blowing = false;
            wind = windVec;
        }
        else
        {
            blowing = true;
            windDir = windVec.normalized;
            wind = windDir * windspeed;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Ground" && !isGround)
        {
            isGround = true;
            isJumping = false;
            _landing.Invoke();
            _currentblockCom = other.GetComponent<JUT_MoveBlock>();
            _currentBlockSound = other.GetComponent<JUT_BlockSound>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Ground")
        {
            isOnAir = true;
            airTime = 0;
            _currentblockCom = null;
            _currentBlockSound = null;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "Ground")
        {
            isOnAir = false;
        }
    }
}


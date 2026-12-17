using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class JUT_System : MonoBehaviour
{
    // == フロアを消す処理に使う変数 ==

    [SerializeField] GameObject _startCheckPoint;
    JUT_CheckPoint startCPCom;

    float height_InitialValue = 3;  //高さの初期値

    public float floreHeight = 6;  //１層の高さ
    public float height_y;  //フロアを生成する高さ
    public float rotate_y;  //フロア生成時の回転

    private int numberOfFloors;  //階数

    public List<GameObject> TowerFlores = new List<GameObject>();   //生成したフロアのプレハブ

    public GameObject _innerwall;  //塔の上の侵入防止壁
    public JUT_InnerWall _innerwallCom; //塔の上の侵入防止壁のコンポーネント
    public Vector3 wallPos;    //_innerwallのポジション
    public Vector3 wallDefoltPos = Vector3.zero; //_innerwallの初期ポジ

    public bool isStarted;  //ゲームが動いている（フロアが１つでも生成されている）
    public float destroyCT; //下からフロアが消えていくCT（秒）
    [SerializeField] float destroyFloreCount;    //フロアを消すまでのカウント



    // == UIに使う変数 ==

    [SerializeField] GameObject _blackvail;
    [SerializeField] GameObject _operationCheckWindw;
    [SerializeField] JUT_CameraCon _cameraCon;
    [SerializeField] GameObject _tutorial;

    [SerializeField] float clickdelay;
   

    private void Start()
    {
        Application.targetFrameRate = 60;

        height_y = 3;
        rotate_y = 0;

        numberOfFloors = 0;

        isStarted = false;
        destroyFloreCount = 0;

        startCPCom = _startCheckPoint.GetComponent<JUT_CheckPoint>();
        _innerwallCom = _innerwall.GetComponent<JUT_InnerWall>();
    }

    private void Update()
    {
        EraseTowerProcess();

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 0;
            _blackvail.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            _cameraCon.enabled = false;
            _tutorial.SetActive(false);
        }
    }

    private void EraseTowerProcess()
    {
        if (isStarted)
        {
            destroyFloreCount += Time.deltaTime;

            if (destroyFloreCount > destroyCT)
            {
                destroyFloreCount = 0;

                //先頭（現在の一番下）のフロアをdestroyしてnullになったlistを開放する
                //Destroy(TowerFlores[0]);

                JUT_BlockBreak blockBreak = TowerFlores[0].GetComponent<JUT_BlockBreak>();
                blockBreak.Break();
                TowerFlores.RemoveAt(0);
            }
        }
    }

    public void ResetTower()
    {
        //生成しているフロアをすべて破壊
        for(int i = TowerFlores.Count - 1; i > -1; i--)
        {
            //Destroy(TowerFlores[i]);

            JUT_BlockBreak blockBreak = TowerFlores[i].GetComponent<JUT_BlockBreak>();
            blockBreak.Break();
            TowerFlores.RemoveAt(i);
        }

        height_y = height_InitialValue;   //生成する高さを初期値に戻す
        rotate_y = 0;   //生成時の回転を０に戻す
        numberOfFloors = 0; //階数を０に戻す

        _startCheckPoint.SetActive(true);   //スタート用のチェックポイントを復活させる
        startCPCom.ChangeisActived(false);   //スタート用のチェックポイントのコンポーネントを機能するようにする

        wallPos = wallDefoltPos; //侵入防止壁の位置をリセットする
        _innerwall.transform.position = wallPos;
        _innerwallCom.ColliderEnabled();

        destroyFloreCount = 0;

        isStarted = false;
    }

    public void ContinueGame()
    {
        StartCoroutine(WaitAndContinue());
    }

    IEnumerator WaitAndContinue()
    {
        yield return new WaitForSecondsRealtime(clickdelay);

        Time.timeScale = 1;
        _cameraCon.enabled = true;
        _blackvail.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        _tutorial.SetActive(true);
    }

    public void ResetGame()
    {
        StartCoroutine(WaitAndReset());
    }

    IEnumerator WaitAndReset()
    {
        yield return new WaitForSecondsRealtime(clickdelay);

        Time.timeScale = 1f;
        _cameraCon.enabled = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoTitle()
    {
        StartCoroutine(WaitAndGoTitle());
    }

    IEnumerator WaitAndGoTitle()
    {
        yield return new WaitForSecondsRealtime(clickdelay);

        Time.timeScale = 1f;
        _cameraCon.enabled = true;
        SceneManager.LoadScene("JUT_StartScene");
    }

    public void ExitGame()
    {
        StartCoroutine(WaitAndExit());
    }

    IEnumerator WaitAndExit()
    {
        yield return new WaitForSecondsRealtime(clickdelay);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    public void OpenOperationCheckWindw()
    {
        StartCoroutine(WaitAndOpenCheckWindw());
    }

    IEnumerator WaitAndOpenCheckWindw()
    {
        yield return new WaitForSecondsRealtime(clickdelay);

        _operationCheckWindw.SetActive(true);
        _blackvail.SetActive(false);
    }

    public void BackOperationCheckWindw()
    {
        StartCoroutine(WaitAndBackCheckWindw());
    }

    IEnumerator WaitAndBackCheckWindw()
    {
        yield return new WaitForSecondsRealtime(clickdelay);

        _operationCheckWindw.SetActive(false);
        _blackvail.SetActive(true);
    }

    public float GetNumberOfFloors()
    {
        return numberOfFloors;
    }

    public void AddNumberOfFloors()
    {
        numberOfFloors++;
    }
}

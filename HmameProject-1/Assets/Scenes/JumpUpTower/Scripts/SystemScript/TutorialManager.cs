using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    bool needTutorial;
    bool canplayTutorial;

    bool needNomalTutorial;
    bool needStartTutorial;

    [SerializeField] List<GameObject> tutorials = new List<GameObject>();
    int tutorial_Num;

    CanvasGroup canvasgroup;

    [SerializeField] float UITutorialTime;
    [SerializeField] float letsTutorialTime;
    [SerializeField] float warningTutorialTime;
    float autoTutorialCount;

    JUT_CheckPoint checkPoint;
    JUT_System system;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // 2個目以降は削除
        }

        needTutorial = true;
        needNomalTutorial = true;
        needStartTutorial = true;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // シーンが切り替わるたびに呼ばれる
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 新しいシーンに「Tutorial」という親（または目印）があるかチェック
        if (GameObject.Find("Tutorial") != null)
        {
            // リストをいったん綺麗にクリア
            tutorials.Clear();

            // ★ポイント: 非アクティブなオブジェクトも含めて名前で探すカスタムメソッドや、
            // 「親から子を全検索する」方法で取得します。
            tutorials.Add(GameObject.Find("CameraTutorial"));
            tutorials.Add(GameObject.Find("MoveTutorial"));
            tutorials.Add(GameObject.Find("RunTutorial"));
            tutorials.Add(GameObject.Find("JumpTutorial"));
            tutorials.Add(GameObject.Find("UITutorial"));
            tutorials.Add(GameObject.Find("StartTutorial"));
            tutorials.Add(GameObject.Find("Let'sTutorial"));
            tutorials.Add(GameObject.Find("WarningTutorial"));

            foreach (GameObject tutorial in tutorials)
            {
                if(tutorial != null) tutorial.SetActive(false);
            }

            canplayTutorial = true;
            tutorial_Num = 0; // 必要に応じてリセット

            checkPoint = GameObject.Find("CheckPoint").GetComponent<JUT_CheckPoint>();
            system = GameObject.Find("JUT_System").GetComponent<JUT_System>();

            if (tutorials[tutorial_Num] != null && needTutorial)
            {
                tutorials[tutorial_Num].SetActive(true);
            }
        }
        else
        {
            ResetneedTutorial();
        }
    }

    private void Update()
    {
        if (needTutorial && canplayTutorial)
        {
            if(canvasgroup == null)
            {
                switch (tutorial_Num)
                {
                    case 0:
                        if(!needNomalTutorial)
                        {
                            tutorial_Num = 4;
                            NextTutorial();
                            return;
                        }

                        if (Input.GetAxis("Mouse X") != 0f || Input.GetAxis("Mouse Y") != 0f)
                        {
                            SaveCanvasGroup();
                        }

                        break;
                    case 1:
                        if (Input.GetAxis("Horizontal") != 0f || Input.GetAxis("Vertical") != 0f)
                        {
                            SaveCanvasGroup();
                        }

                        break;
                    case 2:
                        if ((Input.GetAxis("Horizontal") != 0f || Input.GetAxis("Vertical") != 0f) && (Input.GetKey(KeyCode.LeftShift) || Input.GetMouseButton((int)MouseButton.Right)))
                        {
                            SaveCanvasGroup();
                        }

                        break;
                    case 3:
                        if (Input.GetAxis("Jump") != 0f)
                        {
                            SaveCanvasGroup();
                        }

                        break;
                    case 4:
                        autoTutorialCount += Time.deltaTime;
                        if (autoTutorialCount > UITutorialTime)
                        {
                            autoTutorialCount = 0;
                            needNomalTutorial = false;
                            SaveCanvasGroup();
                        }

                        break;
                    case 5:
                        if(!needStartTutorial)
                        {
                            tutorial_Num = 6;
                            NextTutorial();
                            return;
                        }

                        if (checkPoint.GetisActived())
                        {
                            SaveCanvasGroup();
                        }

                        break;
                    case 6:
                        autoTutorialCount += Time.deltaTime;
                        if (autoTutorialCount > letsTutorialTime)
                        {
                            autoTutorialCount = 0;
                            needStartTutorial = false;
                            SaveCanvasGroup();
                        }

                        break;
                    case 7:
                        if(system.GetNumberOfFloors() < 2) tutorials[tutorial_Num].SetActive(false);
                        else tutorials[tutorial_Num].SetActive(true);

                        if(tutorials[tutorial_Num].activeSelf)
                        {
                            autoTutorialCount += Time.deltaTime;
                            if(autoTutorialCount > warningTutorialTime)
                            {
                                autoTutorialCount = 0;
                                SaveCanvasGroup();
                            }
                        }

                        break;
                }
            }
            else
            {
                EraseTutorial();

                if (canvasgroup.alpha == 0f)
                {
                    NextTutorial();
                }
            }
        }
    }


    private void SaveCanvasGroup()
    {
        canvasgroup = tutorials[tutorial_Num].GetComponent<CanvasGroup>();
        if (canvasgroup == null) NextTutorial();
    }

    private void EraseTutorial()
    {
        float alpha_Num = canvasgroup.alpha;
        alpha_Num -= Time.deltaTime;
        if (alpha_Num < 0)
        {
            alpha_Num = 0;
        }

        canvasgroup.alpha = alpha_Num;
    }

    private void NextTutorial()
    {
        canvasgroup = null;

        foreach (GameObject tutorial in tutorials)
        {
            tutorial.SetActive(false);
        }

        tutorial_Num++;
        if (tutorial_Num == tutorials.Count)
        {
            needTutorial = false;
            return;
        }

        tutorials[tutorial_Num].SetActive(true);
    }

    private void ResetneedTutorial()
    {
        needTutorial = true;
        canplayTutorial = false;
        tutorial_Num = 0;

        needNomalTutorial = true;
        needStartTutorial = true;
    }
}

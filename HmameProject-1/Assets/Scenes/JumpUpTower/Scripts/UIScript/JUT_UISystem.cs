using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JUT_UISystem : MonoBehaviour
{
    //高さに関するUI
    [SerializeField] Text MAX_HeightText;
    [SerializeField] Text HeightText;
    [SerializeField] GameObject _player;

    int _playerheight;
    int _playerMAXheight;


    //天候に関するUI
    [SerializeField] Sprite _raynIcon;
    [SerializeField] Sprite _sunnyIcon;
    [SerializeField] Image _weatherImage;

    [Header("アイコンのRectTransform")]
    public RectTransform iconRect;

    [Header("サイズ設定")]
    public float startSize = 400f;   // 最初のドアップサイズ
    public float endSize = 80f;      // 最終的な小さいサイズ

    [Header("アニメーション時間")]
    public float duration = 1.5f;

    // 画面割合で位置指定（0〜1）
    // 中央 = (0.5, 0.5)　右上 = (0.95, 0.95) など
    private Vector2 startAnchor = new Vector2(0.5f, 0.5f);
    private Vector2 endAnchor;


    //風に関するUI
    [SerializeField] GameObject _windUI;
    [SerializeField] Image _windImage;

    [SerializeField] Camera _camera;
    [SerializeField] JUT_Wind _wind;

    private void Start()
    {
        _playerMAXheight = 0;

        endAnchor = iconRect.anchorMin;
    }


    void Update()
    {
        HeightTextProcess();

        MAX_HeightTextProcess();
    }

    private void HeightTextProcess()
    {
        _playerheight = (int)_player.transform.position.y;

        HeightText.text = _playerheight.ToString() + "m";
    }

    private void MAX_HeightTextProcess()
    {
        if (_playerMAXheight < _playerheight)
        {
            _playerMAXheight = _playerheight;
        }

        MAX_HeightText.text = _playerMAXheight.ToString() + "m" + " / ";
    }

    public void ChangeToRain()
    {
        _weatherImage.sprite = _raynIcon;
        //StartCoroutine(AnimateIcon());
    }

    public void ChangeToSunny()
    {
        _weatherImage.sprite = _sunnyIcon;
        //StartCoroutine(AnimateIcon());
    }

    private IEnumerator AnimateIcon()
    {
        float elapsed = 0f;
        Canvas canvas = FindAnyObjectByType<Canvas>();
        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float eased = Mathf.SmoothStep(0f, 1f, t);

            Vector2 anchorNow = Vector2.Lerp(startAnchor, endAnchor, eased);

            iconRect.anchorMin = anchorNow;
            iconRect.anchorMax = anchorNow;
            iconRect.anchoredPosition = Vector2.zero;

            float size = Mathf.Lerp(startSize, endSize, eased);
            iconRect.sizeDelta = new Vector2(size, size);

            elapsed += Time.deltaTime;
            yield return null; // ここが必須！
        }

        iconRect.anchorMin = endAnchor;
        iconRect.anchorMax = endAnchor;
        iconRect.anchoredPosition = Vector2.zero;
        iconRect.sizeDelta = new Vector2(endSize, endSize);
    }
}

    


using UnityEngine;

public class JUT_MoveWeatherIcon : MonoBehaviour
{
    RectTransform _rt;

    private void Start()
    {
        _rt = GetComponent<RectTransform>();
    }

    void Update()
    {
        _rt.anchoredPosition += new Vector2(-250 / 6 * Time.deltaTime, 0);

        if(_rt.localPosition.x < -140f)
        {
            Destroy(this.gameObject);
        }
    }
}

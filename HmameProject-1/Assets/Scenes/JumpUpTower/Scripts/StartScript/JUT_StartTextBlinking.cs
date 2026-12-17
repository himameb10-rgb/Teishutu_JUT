using UnityEngine;
using UnityEngine.UI;

public class JUT_StartTextBlinking : MonoBehaviour
{
    [SerializeField] Text text;
    float alpha = 1;

    private void Update()
    {
        alpha = Mathf.PingPong(Time.time, 1f);
        text.color = new Color(1,1,1,alpha);
    }
}

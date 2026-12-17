using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class JUT_BlockBreak : MonoBehaviour
{
    [SerializeField] UnityEvent _onDestroy;

    public void Break()
    { 
        var transforms = GetComponentsInChildren<Transform>();
        foreach (Transform t in transforms)
        {
            if (t == this.transform) continue;

            t.gameObject.SetActive(false);
        }

        _onDestroy.Invoke();
        StartCoroutine(DestroyTime());
    }

    IEnumerator DestroyTime()
    {
        yield return new WaitForSeconds(6f);
        Destroy(this.gameObject);
    }
}

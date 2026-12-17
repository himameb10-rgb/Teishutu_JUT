using UnityEngine;

public class JUT_InnerWall : MonoBehaviour
{
    private void Start()
    {
        // Colliderをすべて取得してループ
        var colliders = GetComponentsInChildren<Collider>();
        foreach (var c in colliders) c.enabled = false;
    }

    public void ColliderEnabled()
    {
        if (this.transform.position.y < 6)
        {
            // Colliderをすべて取得してループ
            var colliders = GetComponentsInChildren<Collider>();
            foreach (var c in colliders) c.enabled = false;
        }
        else
        {
            // Colliderをすべて取得してループ
            var colliders = GetComponentsInChildren<Collider>();
            foreach (var c in colliders) c.enabled = true;
        }
    }
}

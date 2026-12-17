using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    [SerializeField] GameObject camera;

    private void Update()
    {
        Vector3 targetvector3 = camera.transform.position;
        targetvector3.y = this.transform.position.y;

        transform.LookAt(targetvector3);
    }
}

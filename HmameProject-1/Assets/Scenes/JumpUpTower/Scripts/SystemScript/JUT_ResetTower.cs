using UnityEngine;

public class JUT_ResetTower : MonoBehaviour
{
    [SerializeField] JUT_System _systemCom;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player" && _systemCom.GetNumberOfFloors() > 1)
        {
            _systemCom.ResetTower();
        }
    }
}

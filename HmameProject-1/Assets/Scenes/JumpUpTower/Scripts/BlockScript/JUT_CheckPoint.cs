using UnityEngine;

public class JUT_CheckPoint : MonoBehaviour
{
    GameObject _generator;
    JUT_FloreGenerator _generatorCom;

    private bool isActived;

    private void Start()
    {
        _generator = GameObject.Find("JUT_FloreGenerator");
        if(_generator != null) _generatorCom = _generator.GetComponent<JUT_FloreGenerator>();

        isActived = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (!isActived)
            {
                _generatorCom.FloreGeneration();
                this.gameObject.SetActive(false);

                isActived = true;
            }
        }
    }

    public void ChangeisActived(bool change)
    {
        isActived = change;
    }

    public bool GetisActived() { return isActived; }
}

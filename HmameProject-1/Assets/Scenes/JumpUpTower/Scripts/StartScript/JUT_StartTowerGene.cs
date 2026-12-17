using System.Collections.Generic;
using UnityEngine;

public class JUT_StartTowerGene : MonoBehaviour
{
    [SerializeField] List<GameObject> FlorePres;

    [SerializeField] Camera _camera;

    private Vector3 GenerationPos;  //フロアを生成する場所
    private Vector3 PreRotate;  //フロアの角度

    private float GenerateTiming;

    private void Start()
    {
        GenerationPos = new Vector3(0, 51, 0);
        PreRotate = Vector3.zero;
        GenerateTiming = 10f;
    }

    private void Update()
    {
        if(_camera.transform.position.y > GenerateTiming)
        {            
            int index = Random.Range(0, FlorePres.Count);   //フロアのプレハブリストからランダムに一つ選ぶ
            GameObject prefab = FlorePres[index];
            GameObject generationPre = Instantiate(prefab, GenerationPos, Quaternion.Euler(PreRotate));   //選ばれたプレハブの位置と回転を調整して生成

            GenerateTiming += 6f;
            GenerationPos.y += 6f;
            PreRotate.y -= 90;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

public class JUT_FloreGenerator : MonoBehaviour
{
    public JUT_System _systemCom;

    public Vector3 GenerationPos;  //フロアを生成する場所
    public Quaternion PreRotate;  //フロアの角度

    [SerializeField] List<GameObject> FlorePres;    //フロアのプレハブリスト

    public void FloreGeneration()
    {        
        GenerationPos = new Vector3(0, _systemCom.height_y, 0);
        PreRotate = Quaternion.Euler(0, _systemCom.rotate_y, 0);

        int index = Random.Range(0, FlorePres.Count);   //フロアのプレハブリストからランダムに一つ選ぶ
        GameObject prefab = FlorePres[index];
        GameObject generationPre = Instantiate(prefab, GenerationPos, PreRotate);   //選ばれたプレハブの位置と回転を調整して生成

        _systemCom.height_y += _systemCom.floreHeight;  //次に生成するプレハブのための高さ調整
        _systemCom.rotate_y -= 90;    //フロアは１層ごとに90度回転させて生成する

        _systemCom.TowerFlores.Add(generationPre);  //systemの生成したプレハブリストに今生成したプレハブを追加する
        _systemCom.AddNumberOfFloors(); //systemの階数を追加する
        if (_systemCom.GetNumberOfFloors() > 1 && !_systemCom.isStarted) _systemCom.isStarted = true;

        _systemCom.wallPos = _systemCom._innerwall.transform.position;  //現在の侵入防止壁の位置を取得
        _systemCom.wallPos.y += 6f; //１フロア分高さを上げる
        _systemCom._innerwall.transform.position = _systemCom.wallPos;  //１フロア分上げたポジションを適用する
        _systemCom._innerwallCom.ColliderEnabled();
    }
}

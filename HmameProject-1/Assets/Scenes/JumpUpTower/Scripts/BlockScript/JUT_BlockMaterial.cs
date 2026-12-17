using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JUT_BlockMaterial : MonoBehaviour
{
    [SerializeField] Vector2 tiling = new Vector2(1, 1);

    private void Start()
    {
        Renderer _renderer = GetComponent<Renderer>();
        MaterialPropertyBlock mpb = new MaterialPropertyBlock();

        // 現在の値を読み込み、Tiling (_MainTex_ST) をセット
        _renderer.GetPropertyBlock(mpb);
        mpb.SetVector("_MainTex_ST", new Vector4(tiling.x, tiling.y, 0, 0));
        _renderer.SetPropertyBlock(mpb);
    }
}

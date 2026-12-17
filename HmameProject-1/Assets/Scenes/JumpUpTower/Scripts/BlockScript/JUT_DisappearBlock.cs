using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class JUT_DisappearBlock : MonoBehaviour
{
    MeshRenderer _render;
    BoxCollider _collider;

    [SerializeField] float CT;
    float ctCount;

    bool isDisappearing;    //  è¡Ç¶ÇƒÇ¢ÇÈÇ∆Ç´ÇÕtrue

    JUT_PlayerCon _playerCon;

    private void Start()
    {
        _render = GetComponent<MeshRenderer>();
        _collider = GetComponent<BoxCollider>();

        ctCount = 0;
    }

    private void Update()
    {
        ctCount += Time.deltaTime;

        if(ctCount > CT)
        {
            ctCount = 0;

            if(!isDisappearing)
            {
                _render.enabled = false;
                _collider.enabled = false;

                if (_playerCon != null)
                {
                    _playerCon.isOnAir = true;
                    _playerCon = null;
                }
            }
            else
            {
                _render.enabled = true;
                _collider.enabled = true;
            }

            isDisappearing = !isDisappearing;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            _playerCon = other.gameObject.GetComponent<JUT_PlayerCon>();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Be_phong : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent(out Lander bp))
        {
            GameManager.Instance.GameWin();
            return;
        }  
    }
}

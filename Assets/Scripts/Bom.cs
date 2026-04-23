using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bom : MonoBehaviour
{
    public enum BombType
    {
        Normal,
        Horizontal,
        Vertical,
        Time
    }

    [SerializeField] BombType bombType;

    private void OnMouseDown()
    {
        if (!LevelManager.Instance.isPlaying) return;

        LevelManager.Instance.BomDown(bombType ,transform.position);
        Destroy(gameObject);
    }
}

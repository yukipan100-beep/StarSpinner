using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JellyfishSkill : MonoBehaviour
{
    SkillManager skillManager;
    private void Awake()
    {
        skillManager = FindObjectOfType<SkillManager>();
    }
    private void OnMouseDown()
    {
        if (!LevelManager.Instance.isPlaying) return;

        Debug.Log("”š”­");

        AudioManager.audioInstance.PlaySE(11);

        LevelManager.Instance.BomDown(transform.position);

        skillManager.OnJellyFishClicked();

        Destroy(gameObject);
    }
}

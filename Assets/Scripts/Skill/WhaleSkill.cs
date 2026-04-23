using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WhaleSkill : MonoBehaviour
{
    /// <summary>
    /// クジラのプレハブにアタッチしているスクリプト
    /// </summary>

    [SerializeField] GameObject wavePrefab;
    [SerializeField] float fadeDuration = 0.5f;

    GameUIManager gameUIManager;

    GameObject waveObject;
    Vector3 waveSpawnPos = new Vector3(-9.5f, 0.3f, 0);
    SpriteRenderer whaleSprite;


    void Start()
    {
        gameUIManager = FindObjectOfType<GameUIManager>();
        whaleSprite = GetComponent<SpriteRenderer>();

        //スキル中はタイマーとタイマーアニメーションを停止
        LevelManager.Instance.StopGameTimer(false);
        gameUIManager.timerGaugeImage.DOPause();

        LevelManager.Instance.SetTouch(false); //ツムを選択できるよう

        Sequence sequence = DOTween.Sequence();

        sequence.Append(whaleSprite.DOFade(0, fadeDuration).SetEase(Ease.InQuart))
            .OnComplete(() =>
            {
                //完全に透明になったら波を生成&自分自身を削除
                GameObject wave = Instantiate(wavePrefab, waveSpawnPos, Quaternion.identity);

                Destroy(gameObject);
            });
    }
}

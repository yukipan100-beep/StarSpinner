using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaveSkill : MonoBehaviour
{
    /// <summary>
    /// 波のプレハブにアタッチしている
    /// </summary>

    List<Fruit> hitFruits = new List<Fruit>();

    [SerializeField] float fadeDuration = 0.5f;
    [SerializeField] float moveDuration = 2f;
    [SerializeField] float moveX = 3.7f;

    [SerializeField] float delay = 1f;

    GameUIManager gameUIManager;
    SpriteRenderer waveSprite;


    private void Start()
    {
        waveSprite = GetComponent<SpriteRenderer>();
        gameUIManager = FindObjectOfType<GameUIManager>();

        PlayWave();
        AudioManager.audioInstance.PlaySE(7); //波のSE
    }
    public void PlayWave()
    {
        Sequence waveSeq = DOTween.Sequence();

        waveSeq.Append(transform.DOMoveX(moveX, moveDuration).SetEase(Ease.OutCirc))
        .Join(waveSprite.DOFade(0, moveDuration))
        .OnComplete(() =>
        {
            foreach (Fruit fruit in hitFruits)
            {
                fruit.SetIsSelect(true); //選択状態
            }

            Sequence delaySeq = DOTween.Sequence();

            delaySeq.AppendInterval(delay) //選択状態を見せるために遅延
            .AppendCallback(() =>
            {
                StartCoroutine(LevelManager.Instance.DestroyFruits(hitFruits.ToList(), true, Vector3.zero, false)); //ツムを削除

                //タイマーを再び進める
                LevelManager.Instance.StopGameTimer(true);
                gameUIManager.timerGaugeImage.DOPlay();

                gameUIManager.SkillBackVisible(false); //背景を明るく
                LevelManager.Instance.SetTouch(true); //ツムを選択できるように

                Destroy(gameObject);
            });
        });
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Fruit fruit = collision.GetComponent<Fruit>();

        if (fruit != null)
        {
            hitFruits.Add(fruit);
        }
    }
}

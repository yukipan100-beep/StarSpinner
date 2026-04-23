using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.U2D;

public class ButterflySkill : MonoBehaviour
{
    /// <summary>
    /// 蝶のプレハブにアタッチしているスクリプト
    /// </summary>

    List<Fruit> hitFruits = new List<Fruit>();

    [Header("アニメーション項目")]
    [SerializeField] float defaultSize = 4;
    [SerializeField] float delay = 0.5f;

    [SerializeField] float destroyDelay = 1f;

    CircleCollider2D circleCollider;
    SpriteRenderer sprite;

    GameUIManager gameUIManager;
    IEnumerator Start()
    {
        gameUIManager = FindObjectOfType<GameUIManager>();
        sprite = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();

        gameObject.transform.localScale = new Vector3(0, defaultSize, defaultSize);
        sprite.color = new Color(1f, 1f, 1f, 0f);
        circleCollider.enabled = true;
        circleCollider.isTrigger = true;

        Animation();

        yield return new WaitForSeconds(destroyDelay); //1秒遅延
        StartCoroutine(LevelManager.Instance.DestroyFruits(hitFruits.ToList(), true, Vector3.zero,false));
        gameUIManager.SkillBackVisible(false);
        LevelManager.Instance.SetTouch(true); //ツムを選択できるように

        Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Fruit fruit = collision.GetComponent<Fruit>();
        if (fruit != null)
        {
            hitFruits.Add(fruit);
        }
    }

    void Animation()
    {
        //スキル中はタイマーとタイマーアニメーションを停止
        LevelManager.Instance.StopGameTimer(false);
        gameUIManager.timerGaugeImage.DOPause();

        Sequence sequence = DOTween.Sequence();
        sequence.Append(gameObject.transform.DOScaleX(defaultSize, delay).SetEase(Ease.OutSine))
            .Join(sprite.DOFade(1, delay))
            .OnComplete(() =>
            {
                foreach(Fruit fruit in hitFruits)
                {
                    //アニメーションが終わってから選択状態にする
                    fruit.SetIsSelect(true);
                }

                LevelManager.Instance.StopGameTimer(true);

                gameUIManager.timerGaugeImage.DOPlay();
            });
    }
}

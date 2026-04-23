using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FlowerSkill : MonoBehaviour
{
    /// <summary>
    /// 花のプレハブにアタッチしているスクリプト
    /// </summary>

    List<Fruit> hitFruits = new List<Fruit>();

    [Header("アニメーション項目")]
    [SerializeField] float delay = 0.5f;
    [SerializeField] float destroyDelay = 1f;

    PolygonCollider2D polygonCollider2D;
    SpriteRenderer sprite;
    GameUIManager gameUIManager;
    IEnumerator Start()
    {
        gameUIManager = FindObjectOfType<GameUIManager>();
        polygonCollider2D = GetComponent<PolygonCollider2D>();
        sprite = GetComponent<SpriteRenderer>();

        gameObject.transform.localScale = Vector3.zero;
        sprite.color = new Color(1f, 1f, 1f, 0f);
        polygonCollider2D.enabled = true;
        polygonCollider2D.isTrigger = true;

        Animation();

        yield return new WaitForSeconds(destroyDelay);
        StartCoroutine(LevelManager.Instance.DestroyFruits(hitFruits.ToList(), true, Vector3.zero, false));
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

        sequence.Append(gameObject.transform.DOScale(Vector3.one, delay))
            .Join(sprite.DOFade(1, delay))
            .OnComplete(() =>
            {
                foreach (Fruit fruit in hitFruits)
                {
                    //アニメーションが終わってから選択状態にする
                    fruit.SetIsSelect(true);
                }

                LevelManager.Instance.StopGameTimer(true);
                gameUIManager.timerGaugeImage.DOPlay();
            });
    }
}

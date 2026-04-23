using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoonTumeSkill : MonoBehaviour
{
    /// <summary>
    /// 月のプレハブにアタッチしているスクリプト
    /// 月の生成はSkillManagerで行っている
    /// </summary>

    [Header("月のスキルで削除する数")]
    [SerializeField] int destroyNum = 20;

    [Header("Duration")]
    [SerializeField] float moveDuration = 0.5f;
    [SerializeField] float starLineDuration = 0.2f;
    [SerializeField] float fadeDuration = 1f;
    [SerializeField] float skillEffectInterval = 0.1f;

    [Header("Star Prefab")]
    [SerializeField] GameObject smallStarPrefab;    //小さい星
    [SerializeField] GameObject middleStarPrefab; //普通の星
    [SerializeField] GameObject bigStarPrefab;    //大きい星

    [SerializeField] GameObject moonSkillEffectPrefab; //effect

    Vector3 effectSpawnPos = new Vector3(0,0,0);

    GameUIManager gameUIManager;
    SpriteRenderer moonSprite;

    void Start()
    {
        gameUIManager = FindObjectOfType<GameUIManager>();
        moonSprite = GetComponent<SpriteRenderer>();

        CreateStars(); //星の生成
        Animation();
    }

    //星の生成場所
    readonly Vector3[] spaqnPositions =
    {
        new Vector3(-2f, 9.5f, 0f),
        new Vector3(-1.25f, 9.5f, 0f),
        new Vector3(-0.5f, 9.5f, 0f),
        new Vector3(0.5f, 9.5f, 0f),
        new Vector3(1.5f, 9.5f, 0f),
        new Vector3(2.25f, 9.5f, 0f),
    };

    //星を移動する場所
    readonly float[] targetY =
    {
        4f, 5.5f, 4.8f, 5.8f, 5f, 2f
    };

    List<GameObject> stars = new List<GameObject>();


    void CreateStars() //星の生成
    {
        GameObject[] prefabs =
        {
            bigStarPrefab,
            smallStarPrefab,
            middleStarPrefab,
            smallStarPrefab,
            bigStarPrefab,
            middleStarPrefab
        };

        for(int i = 0; i < prefabs.Length; i++)
        {
            stars.Add(Instantiate(prefabs[i], spaqnPositions[i], Quaternion.identity));
        }
    }

    void Animation()
    {
        //初めは透明
        moonSprite.DOFade(0, 0);

        //スキル中はタイマーとタイマーアニメーションを停止
        LevelManager.Instance.StopGameTimer(false);
        gameUIManager.timerGaugeImage.DOPause();

        Sequence sequence = DOTween.Sequence();

        //月の処理
        sequence.Append(moonSprite.DOFade(1, moveDuration))
            .Join(transform.DOMoveY(0, moveDuration).SetEase(Ease.OutBack)) //画面中央に月を移動
            .AppendInterval(skillEffectInterval);

        float starStartTime = sequence.Duration() + 0.2f;

        //星を落ろす
        //Insert(開始時間, Tween)　AppendIntervalと違って前のTweenが動いているときにも実行できる(同時再生ができる)
        for (int i = 0; i < stars.Count; i++)
        {
            sequence.Insert(starStartTime + starLineDuration * i, stars[i].transform.DOMoveY(targetY[i], moveDuration).SetEase(Ease.OutBack));
        }

        GameObject moonSkillEffect = Instantiate(moonSkillEffectPrefab, effectSpawnPos, Quaternion.identity); //effectを生成
        
        if (moonSkillEffect != null)
        {
            Debug.Log("生成しました");
        }

        sequence.AppendInterval(skillEffectInterval)

        //透明に
        .Append(moonSprite.DOFade(0, fadeDuration));

        foreach(GameObject star in stars) //星のSpriteRendererを取得して透明にする
        {
            sequence.Join(star.GetComponent<SpriteRenderer>().DOFade(0, fadeDuration));
        }

        sequence.AppendCallback(() =>
        {
            LevelManager.Instance.MoonSkill(destroyNum); //ランダム削除処理

            gameUIManager.SkillBackVisible(false);
            LevelManager.Instance.StopGameTimer(true);
            gameUIManager.timerGaugeImage.DOPlay();
            LevelManager.Instance.SetTouch(true); //ツムを選択できるように

            Destroy(moonSkillEffect);
            Destroy(gameObject);
        });
    }
}

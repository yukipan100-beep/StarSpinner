using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using UnityEngine.UI;
public class LoadManager : MonoBehaviour
{
    [Header("フェードイン処理")]
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration = 1.5f;

    [Header("マスク処理")]
    [SerializeField] GameObject startMask;
    [SerializeField] SpriteRenderer yellowSP;

    [Header("マスクサイズ")]
    Vector3 startMaskSize = new Vector3(26, 26, 26);
    Vector3 maskAmongSize = new Vector3(2.5f, 2.5f, 2.5f); //マスクをパンチする時のサイズ(中間サイズ)

    [Header("パンチの倍率")]
    [SerializeField] float punchScaleRate = 0.1f;

    [Header("かかる時間")]
    [SerializeField] float startDuration = 0.5f;
    [SerializeField] float punchDuration = 0.5f;
    [SerializeField] float closeDuration = 1;

    [Header("弾性")]
    [SerializeField] float elasticity = 0.8f;

    [Header("振動回数")]
    [SerializeField] int punchVibrato = 8;

    [Header("アニメーションが終わってから何秒後にシーン遷移するか")]
    [SerializeField] float nextSceneDelay = 1f;

    [Header("ゲームシーンの時のアニメーション時間")]
    [SerializeField] float gameDuration = 1f;

    bool isTapButton = false; //ボタンの連打防止
    string sceneName;

    GameUIManager gameUIManager;
    TitleUIManager titleUIManager;

    void Start()
    {
        gameUIManager = FindObjectOfType<GameUIManager>();
        titleUIManager = FindObjectOfType<TitleUIManager>();

        yellowSP.enabled = true;
        sceneName = SceneManager.GetActiveScene().name;

        if (fadeImage != null) fadeImage.enabled = true;

        if (sceneName == "TitleScene")
        {
            TitleFadeIn();
        }
        else if (sceneName == "GameScene")
        {
            StarFadeIn();
        }
    }


    public void LoadSceneWithStarFadeOut(int index) //シーン遷移とフェードアウト
    {
        if (titleUIManager != null) titleUIManager.NotSettingTume(); //ツムをセットしなかった場合蝶のツムをセット

        startMask.transform.localScale = startMaskSize;

        if (isTapButton) return;
        isTapButton = true;

        Sequence sequence = DOTween.Sequence();

        //小さくしていく
        //途中で少し大きくさせる
        //完全にサイズを0にする
        sequence.Append(startMask.transform.DOScale(maskAmongSize, startDuration)).SetEase(Ease.InCubic)
             .Append(startMask.transform.DOPunchScale(
                 maskAmongSize * punchScaleRate, //パンチ力
                 punchDuration,                  //かかる時間
                 punchVibrato,                   //振動回数
                 elasticity))                    //弾性
            .Append(startMask.transform.DOScale(0, closeDuration)).SetEase(Ease.InQuad)
            .AppendInterval(nextSceneDelay)
            .OnComplete(() =>
            {
                //フェードアウト終了後シーン遷移
                LoadScene(index);
            });
    }

    void LoadScene(int index)
    {
        switch (index)
        {
            case 0:
                SceneManager.LoadScene("TitleScene");
                break;
            case 1:
                SceneManager.LoadScene("GameScene");
                break;
        }
    }

    void TitleFadeIn() //黒画面のフェードイン(タイトルの時)
    {
        fadeImage.DOFade(0, fadeDuration).SetEase(Ease.OutQuad).
            OnComplete(() =>
            {
                fadeImage.enabled = false;
            });
    }

    void StarFadeIn() //フェードアウト
    {
        startMask.transform.localScale = Vector3.zero;
        startMask.transform.DOScale(startMaskSize, gameDuration).SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                gameUIManager.CountDownTextAnimation(); //カウントダウン開始
            });
    }
}

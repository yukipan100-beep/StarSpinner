using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    public Image timerGaugeImage;

    [SerializeField] Button shuffleButton; //シャッフル

    [Header("ゲーム開始時のテキストアニメーション")]
    [SerializeField] Text CountDownText;
    [SerializeField] float CountDownTextDuration = 0.1f;
    [SerializeField] float nextTextDelay = 0.8f;
    [HideInInspector] public bool isCountDownFinish = false;

    [Header("ゲームを一時停止")]
    [SerializeField] Button pauseButton;
    [SerializeField] Button closeButton;
    [SerializeField] Button goTitleButton; //タイトルに戻るボタン
    [SerializeField] CanvasGroup pausePanel;
    [SerializeField] float audioPanelDuration = 0.5f;
    [SerializeField] float openTargetPosY = -300f; //開くの場所
    [SerializeField] float startPosY = -1000; //開く前の場所
    private RectTransform pausePanelRect;

    [SerializeField] Image blackImage; //ポーズ中他のボタンを押せなくするため
    [SerializeField] Image pauseButtonImage;
    [SerializeField] Sprite[] pauseImages;

    [Header("ボタンと押したときのパンチ力")]
    [SerializeField] float punchForce = 0.1f;

    [Header("スキル")]
    [SerializeField] Button skillButton; //スキル発動ボタン
    [SerializeField] Image skillButtonFill;
    int currentSkillCount;
    TumeData currentTume;

    [Header("タイトルで選んだツム画像を表示")]
    [SerializeField] Image skillTumeImage;

    [Header("スキルがたまったときのエフェクト")]
    public bool isSkillAnimation = false; //スキルが溜まった1回しかエフェクトを出さないように
    [SerializeField] float tumeSizeChange = 1.5f; //ツム画像の拡大
    [SerializeField] float sizeChangeDelay = 0.5f;
    [SerializeField] float sizeChangeBackDelay = 0.1f;

    [SerializeField] GameObject circleEffect;
    [SerializeField] float circleSizeChange = 3f; //サークルの拡大

    [Header("スキル演出時の背景")]
    [SerializeField] GameObject skillBackImage;

    [Header("タイムボムを消したときに生成するテキスト")]
    [SerializeField] GameObject timerUpTextPrefab;
    [SerializeField] float textLifeTime = 1.5f;
    [SerializeField] Transform timerUpTextPos;
    [SerializeField] Transform parent;

    [Header("ゲーム終了時のテキストアニメーション")]
    [SerializeField] Text gameFinishText;
    [SerializeField] float gameFinishTextDuration = 0.1f;

    [SerializeField] Button[] allButtons;
    Tween timerTween;
    bool hasTimerStarted = false; //タイマーアニメーションのフラグ

    LoadManager loadManager;
    AudioManager audioManager;
    SkillManager skillManager;
    void Start()
    {
        currentTume = TitleSelectTumeData.selectTumeData; //タイトルで選んだツムのを取得

        if(skillTumeImage != null && currentTume != null)
        {
            skillTumeImage.sprite = currentTume.tumeSprite; //タイトルで選んだツムをスキルボタンの場所に表示
            skillTumeImage.raycastTarget = false;
        }
           
        Debug.Log("セットされたツム　" + currentTume);

        skillButton.enabled = false; //スキルボタンを押せないように
        skillButtonFill.fillAmount = 0f; //スキルのゲージを0に

        //最初は大きさを1に
        circleEffect.transform.localScale = Vector3.one;
        skillTumeImage.transform.localScale = Vector3.one;

        pausePanelRect = pausePanel.GetComponent<RectTransform>();
        audioManager = FindObjectOfType<AudioManager>();
        loadManager = FindObjectOfType<LoadManager>();
        skillManager = FindObjectOfType<SkillManager>();

        //最初は少し下に配置
        pausePanelRect.anchoredPosition = new Vector2(0, startPosY);

        CountDownText.text = "3";
        CountDownText.transform.localScale = Vector3.zero;
        CountDownText.transform.localEulerAngles = new Vector3(0, 0, -180);

        gameFinishText.text = "Finish!";
        gameFinishText.transform.localScale = Vector3.zero;

        timerGaugeImage.fillAmount = 1;

        pausePanel.alpha = 0;
        pausePanel.interactable = false;
        pausePanel.blocksRaycasts = false;
        blackImage.raycastTarget = false;

        shuffleButton.onClick.AddListener(() =>
        {
            LevelManager.Instance.AllFruits();
            ButtonAnimation(shuffleButton);

            audioManager.PlaySE(1); //シャッフルボタンを押したときの効果音再生
        });

        goTitleButton.onClick.AddListener(() =>
        {
            goTitleButton.enabled = false;
            loadManager.LoadSceneWithStarFadeOut(0);
        });

        skillButton.onClick.AddListener(() => //スキルのボタン処理
        {
            skillManager.UseSkill(TitleSelectTumeData.selectTumeData);

            skillBackImage.SetActive(true); //背景を少し暗く
            ButtonAnimation(skillButton);

            ResetSkill();
        });

        pauseButton.onClick.AddListener(OpenPausePanel);
        closeButton.onClick.AddListener(ClosePausePanel);

        skillBackImage.SetActive(false);

        //すべてのボタンに効果音を適応
        foreach (Button button in allButtons)
        {
            button.onClick.AddListener(() =>
            {
                audioManager.PlaySE(0);
            });
        }
    }
    private void Update()
    {
        if (isCountDownFinish && !hasTimerStarted)
        {
            if(timerTween != null) timerTween.Kill(); //Tweenが残っていたら削除する

            TimerAmountAnimation(LevelManager.Instance.gameTime); //タイマーアニメーションスタート
            hasTimerStarted = true;
        }
    }

    public void AddSkillCount(int addCount) //スキルゲージを加算
    {
        currentSkillCount += addCount;

        skillButtonFill.fillAmount = (float)currentSkillCount / currentTume.skillNeedCount;

        if (currentSkillCount >= currentTume.skillNeedCount && !isSkillAnimation) //スキルがたまったとき(発動可能)
        {
            isSkillAnimation = true;
            AudioManager.audioInstance.PlaySE(5); //スキルがたまった時のSE
            Debug.Log("<color = green> スキル発動可能</color>");
            SkillMaxAnimation(); //スキル可能アニメーション
            currentSkillCount = currentTume.skillNeedCount;
            SkillReady();
        }
    }

    void SkillReady() //スキル発動
    {
        Debug.Log("スキル発動");
        skillButton.enabled = true;
    }
    void ResetSkill() //スキルを使ったらリセット
    {
        Debug.Log("スキルリセット");
        skillButtonFill.fillAmount = 0f;
        currentSkillCount = 0;
        skillButton.enabled = false;
        isSkillAnimation = false;
    }

    public void SkillBackVisible(bool isBackVisible) //スキル発動時に背景を少し暗くするか
    {
        skillBackImage.SetActive(isBackVisible);
    }

    void TimerAmountAnimation(float amount) //ゲーム時間のタイマー画像のアニメーション
    {
        //呼んだ瞬間のamount(秒数)Tweenの再生時間が固定
        //そのあとgameTimeが増えてもTweenの再生時間は変わらない
        timerTween = timerGaugeImage.DOFillAmount(0, amount).SetEase(Ease.Linear); 
    }

    public void RestartTimerTween() //タイムボムを消したとき秒数が増えるのでこのメソッドで現在のゲーム時間のタイマーアニメーションを再生
    {
        //現在動いてるTweenを止める
        if(timerTween != null) timerTween.Kill();
        float remainingTime = LevelManager.Instance.gameTime;

        //増えたゲーム時間をUIに反映
        timerGaugeImage.fillAmount = Mathf.Clamp01(remainingTime / 60);

        timerTween = timerGaugeImage.DOFillAmount(0, remainingTime).SetEase(Ease.Linear);
    }

    void OpenPausePanel()
    {
        if (!isCountDownFinish) return; //カウントダウン中は押せなくする
        if (!LevelManager.Instance.isPlaying) return; //ゲーム終了後押せなくする

        pauseButtonImage.sprite = pauseImages[0];
        pausePanel.interactable = true;
        pausePanel.blocksRaycasts = true;
        blackImage.raycastTarget = true;

        Sequence sequence = DOTween.Sequence();

        sequence.Append(pausePanelRect.DOAnchorPosY(openTargetPosY, audioPanelDuration).SetEase(Ease.OutQuint))
            .Join(pausePanel.DOFade(1, audioPanelDuration));

        timerGaugeImage.DOPause();
        //Time.timeScale = 0;
        LevelManager.Instance.StopGameTimer(false);
    }
    void ClosePausePanel()
    {
        pauseButtonImage.sprite = pauseImages[1];
        pausePanel.interactable = false;
        pausePanel.blocksRaycasts = false;
        blackImage.raycastTarget = false;


        Sequence sequence = DOTween.Sequence();

        sequence.Append(pausePanelRect.DOAnchorPosY(startPosY, audioPanelDuration).SetEase(Ease.OutQuint))
            .Join(pausePanel.DOFade(0, audioPanelDuration));


        timerGaugeImage.DOPlay();
        //Time.timeScale = 1;
        LevelManager.Instance.StopGameTimer(true);
    }
    void ButtonAnimation(Button button) //ボタンを押したときにアニメーション
    {
        button.transform.DOKill();
        button.transform.localScale = Vector3.one;
        button.transform.DOPunchScale(Vector3.one * punchForce, 0.5f); //punchForceはボタンのScaleからの差分
    }

    public void CountDownTextAnimation() //ゲーム開始時のテキストアニメーション
    {
        //大きさは0で回転は-180
        CountDownText.transform.localScale = Vector3.zero;
        CountDownText.transform.localEulerAngles = new Vector3(0, 0, -180);

        Sequence sequence = DOTween.Sequence();

        //大きさを0にして回転も0に
        //そのあとに大きさを0にして回転を-180にしている
        sequence.Append(CountDownText.transform.DOScale(1, CountDownTextDuration).SetEase(Ease.OutCubic))
        .Join(CountDownText.transform.DORotate(Vector3.zero, CountDownTextDuration))
        .AppendInterval(nextTextDelay)
        .Append(CountDownText.transform.DOScale(0, CountDownTextDuration).SetEase(Ease.InQuad))
            .AppendCallback(() =>
            {
                CountDownText.text = "2";
                CountDownText.transform.localEulerAngles = new Vector3(0, 0, -180);
            })
        .Append(CountDownText.transform.DOScale(1, CountDownTextDuration).SetEase(Ease.OutBack))
        .Join(CountDownText.transform.DORotate(Vector3.zero, CountDownTextDuration))
        .AppendInterval(nextTextDelay)
        .Append(CountDownText.transform.DOScale(0, CountDownTextDuration).SetEase(Ease.InQuad))
         .AppendCallback(() =>
         {
             CountDownText.text = "1";
             CountDownText.transform.localEulerAngles = new Vector3(0, 0, -180);
         })
       .Append(CountDownText.transform.DOScale(1, CountDownTextDuration).SetEase(Ease.OutBack))
        .Join(CountDownText.transform.DORotate(Vector3.zero, CountDownTextDuration))
        .AppendInterval(nextTextDelay)
        .Append(CountDownText.transform.DOScale(0, CountDownTextDuration).SetEase(Ease.InQuad))
        .AppendCallback(() =>
        {
            CountDownText.text = "GO";
        })
        .Append(CountDownText.transform.DOScale(1, CountDownTextDuration).SetEase(Ease.OutBack))
        .AppendInterval(nextTextDelay)
        .Append(CountDownText.transform.DOScale(0, CountDownTextDuration).SetEase(Ease.InQuad))
        .OnComplete(() =>
        {
            isCountDownFinish = true;
        });
    }

    public void GameFinishText() //ゲーム終了時に表示するテキスト
    {
        gameFinishText.transform.localScale = Vector3.zero;

        Sequence sequence = DOTween.Sequence();

        sequence.Append(gameFinishText.transform.DOScale(1, gameFinishTextDuration).SetEase(Ease.OutBack))
        .AppendInterval(nextTextDelay)
        .Append(gameFinishText.transform.DOScale(0, gameFinishTextDuration).SetEase(Ease.InQuad));
    }

    public void SkillMaxAnimation() //ツムのスキルがたまったときのアニメーション
    {
        Debug.Log("アニメーション実行");
        Sequence skillanimation = DOTween.Sequence();

        Image circlimage = circleEffect.GetComponent<Image>();

        skillanimation.Append(skillTumeImage.transform.DOScale(tumeSizeChange, sizeChangeDelay).SetEase(Ease.OutCirc))
            .Append(skillTumeImage.transform.DOScale(1, sizeChangeBackDelay).SetEase(Ease.OutCirc))
            .Join(circleEffect.transform.DOScale(circleSizeChange, sizeChangeDelay).SetEase(Ease.OutCirc))
            .Join(circlimage.DOFade(0, sizeChangeDelay).SetEase(Ease.OutCirc))
            .OnComplete(() =>
            {
                circlimage.DOFade(1, 0);
                circleEffect.transform.localScale = Vector3.one;
            });
    }

    private void OnEnable()
    {
        LevelManager.Instance.TimerBombEvent += spawnTimerUpPrefab;
    }

    private void OnDisable()
    {
        LevelManager.Instance.TimerBombEvent -= spawnTimerUpPrefab;
    }
    private void spawnTimerUpPrefab()
    {
        GameObject timerUpObj = Instantiate(timerUpTextPrefab, timerUpTextPos.position ,Quaternion.identity, parent);
        if(timerUpObj != null)
        {
            Debug.Log("生成しました");
        }
        else
        {
            Debug.Log("生成に失敗しました");

        }

            Destroy(timerUpObj, textLifeTime); //アニメーションが終わったら消すようにしたい
        
        Debug.Log("タイマー増加テキスト生成");
    }
}

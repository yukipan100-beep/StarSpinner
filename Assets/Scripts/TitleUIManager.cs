using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static LevelManager;

public class TitleUIManager : MonoBehaviour
{
    [Header("ツムデータ")]
    [SerializeField] TumeData[] allTumeData;
    TumeData selectTumeData; //仮選択

    [Header("音量設定パネルのアニメーション")]
    private RectTransform audioPanelRect;
    [SerializeField] CanvasGroup audioPanel;
    [SerializeField] float audioPanelDuration = 0.5f;
    [SerializeField] float openTargetPosY = -300f; //開くの場所
    [SerializeField] float startAudioPanelPosY = -1000; //開く前の場所

    [SerializeField] Button auidSettingButton;
    [SerializeField] Button closeAudioSettingButton;

    [Header("ツムを選択するパネル")]
    [SerializeField] CanvasGroup tumeSelectCanvas;
    [SerializeField] Button tumeSelectOpenButton; //ツムを選択パネルを開くボタン
    [SerializeField] Button tumeSelectCloseButton;//ツムを選択を閉じるボタン
    [SerializeField] float tumeSelectPanelDuration = 0.5f;
    private float startPanelPos = -3400f;
    RectTransform tumeSelectPanelRect;

    [Header("ツムの選択を確定するボタン")]
    [SerializeField] Button settingTumeButton; //ツムのセットを確定するボタン


    [Header("ツムのセットを確定するボタンを表示させるパネル(CanvasGroup)")]
    [SerializeField] CanvasGroup setTumeTextPanelCanvasGroup;
    [Header("ツムのセットを確定するボタンを表示させるパネル(Object)")]
    [SerializeField] GameObject setTumeTextPanel; //ツムのセットを確定するボタンを表示されるパネル
    [Header("ツムのセットパネルを閉じるボタン(どこを押しても閉じる)")]
    [SerializeField] Button closeOnSettingTumePanelButton;

    [SerializeField] float setTumeTextPanelDelay = 0.5f;

    [Header("ツム選択中の画像")]
    [SerializeField] Image selectTumeImage;

    [SerializeField] Text tumeSkillText;

    [Header("スタートボタン")]
    [SerializeField] Button startButton;

    [Header("ボタンに効果音適応")]
    [SerializeField] Button[] allButtons;

    [Header("ランキング処理")]
    [SerializeField] CanvasGroup rankingGroup;
    [SerializeField] RectTransform rankingPanel; //ランキングパネル
    [SerializeField] float startRankingPosX = -1500f; //スタート時の場所
    [SerializeField] float rankingPanelDuration = 0.5f;

    [SerializeField] Text rank1Text;
    [SerializeField] Text rank2Text;
    [SerializeField] Text rank3Text;

    [SerializeField, Header("ランキングが入れ替わったときに表示するアイコン")]
    private Image rankingChangeImage;


    bool isShowing = false;
    Tween rankingTween;

    LoadManager loadManager;

    void Start()
    {
        loadManager = FindObjectOfType<LoadManager>();

        audioPanelRect = audioPanel.GetComponent<RectTransform>();
        tumeSelectPanelRect = tumeSelectCanvas.GetComponent<RectTransform>();

        //最初から蝶を仮選択状態に
        selectTumeData = allTumeData[0];

        //最初は少し下に配置
        audioPanelRect.anchoredPosition = new Vector2(0, startAudioPanelPosY);
        tumeSelectCanvas.alpha = 0;

        setTumeTextPanel.transform.localScale = Vector3.zero;

        auidSettingButton.onClick.AddListener(OpenAudioSetteingPanel);
        closeAudioSettingButton.onClick.AddListener(CloseAudioSettingPanel);
        tumeSelectOpenButton.onClick.AddListener(OpenTumeSelectPanel);
        tumeSelectCloseButton.onClick.AddListener(CloseTumeSelectPanel);
        settingTumeButton.onClick.AddListener(OnSettingTume);
        closeOnSettingTumePanelButton.onClick.AddListener(CloseOnSettingTumePanelButton);
        if (startButton != null)
        {
            startButton.onClick.AddListener(() =>
            {
                startButton.enabled = false;
                loadManager.LoadSceneWithStarFadeOut(1);
            });
        }

        audioPanel.alpha = 0;
        audioPanel.interactable = false;
        audioPanel.blocksRaycasts = false;

        setTumeTextPanelCanvasGroup.interactable = false;
        setTumeTextPanelCanvasGroup.blocksRaycasts = false;

        //すべてのボタンに効果音を適応
        foreach (Button button in allButtons)
        {
            button.onClick.AddListener(() =>
            {
                AudioManager.audioInstance.PlaySE(0);
            });
        }

        //スタート時ランキングパネルの場所を固定
        rankingPanel.anchoredPosition = new Vector2(startRankingPosX, rankingPanel.anchoredPosition.y);
        rankingGroup.alpha = 0;

        ShowRankingChange();
    }

    public void OnSelectTume(TumeData tumeData) //選択中のツムボタンを押した時（ツムの説明などを表示。※仮選択）　インスペクターで表示されない
    {
        selectTumeData = tumeData;

        Debug.Log("ツムの説明テキストを表示");
        Debug.Log("仮選択　" + selectTumeData);

        if (selectTumeData == null)
        {
            Debug.LogWarning("ツムが何も選択されていません");
        }

        //UIに反映　
        selectTumeImage.sprite = selectTumeData.tumeSprite;
        tumeSkillText.text = selectTumeData.tumeExplanation;

    }
    public void SelectButterfly()
    {
        OnSelectTume(allTumeData[0]); //蝶
    }
    public void SelectFlower()
    {
        OnSelectTume(allTumeData[1]); //花
    }
    public void SelectJellyFish()
    {
        OnSelectTume(allTumeData[2]); //クラゲ
    }
    public void SelectJMoon()
    {
        OnSelectTume(allTumeData[3]); //月
    }
    public void SelectJWhale()
    {
        OnSelectTume(allTumeData[4]); //クジラ
    }

    public void OnSettingTume() //選択したツムを確定
    {
        setTumeTextPanelCanvasGroup.interactable = true;
        setTumeTextPanelCanvasGroup.blocksRaycasts = true;

        Sequence sequence = DOTween.Sequence();

        //表示
        sequence.Append(setTumeTextPanel.transform.DOScale(Vector3.one, setTumeTextPanelDelay).SetEase(Ease.OutCirc))
            .Join(setTumeTextPanelCanvasGroup.DOFade(1, setTumeTextPanelDelay).SetEase(Ease.OutCirc));

        TitleSelectTumeData.selectTumeData = selectTumeData; //タイトルで選択したツムの種類を伝えて保存

        if (selectTumeData == null)
        {
            Debug.LogWarning("ツムが何も選択されていません");
        }

        Debug.Log("確定　" + selectTumeData.skillType);
    }

    void CloseOnSettingTumePanelButton() //ツムのセットパネルを閉じるボタン(どこを押しても閉じる)処理
    {
        setTumeTextPanelCanvasGroup.interactable = false;
        setTumeTextPanelCanvasGroup.blocksRaycasts = false;

        Sequence sequence = DOTween.Sequence();

        //表示
        sequence.Append(setTumeTextPanel.transform.DOScale(Vector3.zero, setTumeTextPanelDelay).SetEase(Ease.OutCirc))
            .Join(setTumeTextPanelCanvasGroup.DOFade(1, setTumeTextPanelDelay).SetEase(Ease.OutCirc));
    }

    public void NotSettingTume() //ツムを確定せずにスタートした場合
    {
        if (TitleSelectTumeData.selectTumeData == null)
        {
            TitleSelectTumeData.selectTumeData = allTumeData[0];
            Debug.Log("デフォルトのツムセット:" + allTumeData[0].skillType);
        }
    }

    public void OpenAudioSetteingPanel() //音量設定パネルを開く
    {
        auidSettingButton.enabled = false;

        audioPanel.interactable = true;
        audioPanel.blocksRaycasts = true;
        Sequence sequence = DOTween.Sequence();

        sequence.Append(audioPanelRect.DOAnchorPosY(openTargetPosY, audioPanelDuration).SetEase(Ease.OutQuint))
            .Join(audioPanel.DOFade(1, audioPanelDuration));
    }

    public void CloseAudioSettingPanel() //音量設定パネルを閉じる
    {
        auidSettingButton.enabled = true;

        audioPanel.interactable = false;
        audioPanel.blocksRaycasts = false;
        Sequence sequence = DOTween.Sequence();

        sequence.Append(audioPanelRect.DOAnchorPosY(startAudioPanelPosY, audioPanelDuration).SetEase(Ease.OutQuint))
            .Join(audioPanel.DOFade(0, audioPanelDuration));
    }

    void OpenTumeSelectPanel() //ツム選択パネルを開く
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(tumeSelectPanelRect.DOAnchorPosY(0, tumeSelectPanelDuration).SetEase(Ease.OutQuint))
            .Join(tumeSelectCanvas.DOFade(1, tumeSelectPanelDuration));
    }

    void CloseTumeSelectPanel() //ツム選択パネルを閉じる
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(tumeSelectPanelRect.DOAnchorPosY(startPanelPos, tumeSelectPanelDuration).SetEase(Ease.OutQuint))
            .Join(tumeSelectCanvas.DOFade(0, tumeSelectPanelDuration));
    }

    public void ShowRankingPanel() //ランキングパネルを表示
    {
        if (isShowing) return;

        isShowing = true;
        rankingTween.Kill();

        LoadRanking(); //ロード

        rankingTween = DOTween.Sequence()
           .Append(rankingGroup.DOFade(1f, rankingPanelDuration))
           .Join(rankingPanel.DOAnchorPosX(0, rankingPanelDuration))
           .SetEase(Ease.OutCubic);

        rankingChangeImage.enabled = false;
    }

    public void HideRankingPanel() //ランキングパネルを非表示
    {
        if (!isShowing) return;

        isShowing = false;
        rankingTween.Kill();

        rankingTween = DOTween.Sequence()
            .Append(rankingGroup.DOFade(0,rankingPanelDuration))
            .Join(rankingPanel.DOAnchorPosX(startRankingPosX, rankingPanelDuration)
            .SetEase(Ease.InCubic));
    }

    void LoadRanking() //ランキングロード
    {
        int rank1 = PlayerPrefs.GetInt(RankingKeys.rank1Key, 0);
        int rank2 = PlayerPrefs.GetInt(RankingKeys.rank2Key, 0);
        int rank3 = PlayerPrefs.GetInt(RankingKeys.rank3Key, 0);

        rank1Text.text = rank1.ToString("N0");
        rank2Text.text = rank2.ToString("N0");
        rank3Text.text = rank3.ToString("N0");
    }

    public void ShowRankingChange() //ランキングアイコン表示
    {
        if (GameResultDat.isRankingChanged)
        {
            rankingChangeImage.enabled = true;
        }
        else
        {
            rankingChangeImage.enabled = false;
        }
    }
}

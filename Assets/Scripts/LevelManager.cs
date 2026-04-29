using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using System;
using DG.Tweening;

public class LevelManager : MonoBehaviour
{
    public event Action TimerBombEvent;

    List<Fruit> allFruits = new List<Fruit>(); //すべてのフルーツ

    List<Fruit> selectFruites = new List<Fruit>(); //選択中のフルーツ

    TumeData selectID = null;
    public static LevelManager Instance { get; private set; } //取得専用

    [SerializeField] GameObject[] fruitPrefabs;

    [SerializeField] int fruiteDestroyCount = 3; //フルーツを消すために必要な数

    [Header("ツムが消えるインターバル時間")]
    float destroyInterval = 0.05f;

    [Header("フルーツをつなげれる範囲")]
    [SerializeField] float fruitConnectRange = 1.5f; //フルーツを繋ぐ範囲

    [Header("生成するボムの種類")]
    [SerializeField] GameObject[] bombType;

    [Header("ノーマルボムを生成する確率")]
    [SerializeField] float normalBombRate = 0.8f;

    [Header("ボムを生成するために必要なフルーツの数")]
    [SerializeField] int bomSpawnCount = 7;

    [Header("ボムで消す範囲")]
    [SerializeField] float bomDestroyRange = 1.5f;

    [Header("ボムを消したときのエフェクトアニメーション")]
    [SerializeField] GameObject verticalBombEffecPrefab; //縦に消えるボムのエフェクトアニメーション
    [SerializeField] GameObject horizontalBombEffectPrefab; //横に消えるボムのエフェクトアニメーション

    [Header("ゲームが終わってから何秒後にシーン遷移するか")]
    [SerializeField] float sceneChangeDelay = 2f;

    [Header("ツムが消えたときのエフェクト処理")]
    [SerializeField] GameObject effectPrefab;
    [SerializeField] float effectLifeTime = 3f; //生成してから何秒後に消すか

    [Header("タイムボムを消したときの増加時間")]
    public int addGameTimer = 2;

    [Header("スコア関連")]
    [SerializeField] Text scoreText;
    [SerializeField] float addScoreDuration = 1f;
    int score = 0;

    [SerializeField] Text timerText;
    public float gameTime = 60f;
    [HideInInspector] public bool isPlaying = true; //プレイ中状態   

    [SerializeField] LineRenderer lineRenderer;

    public bool CanTouch { get; private set; } = true; //ツムをクリックできるか

    bool hasSpawned = false; //最初にフルーツ生成を１回に制限

    GameUIManager gameUIManager;
    LoadManager loadManager;
    TitleUIManager titleUIManager;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        loadManager = FindObjectOfType<LoadManager>();
        gameUIManager = FindObjectOfType<GameUIManager>();
        titleUIManager = FindObjectOfType<TitleUIManager>();

        scoreText.text = "0";
    }

    void Update()
    {
        if (gameUIManager.isCountDownFinish && !hasSpawned) //カウントダウンが終わったら1回だけ実行
        {
            FruitSpawn(40); //ゲーム開始時、ツムを40個生成

            hasSpawned = true;
        }

        if (gameUIManager.isCountDownFinish) //カウントダウンが終わったらマイフレーム実行
        {
            GameTimer();
            LineRendererUpdate();
        }
    }

    void GameTimer()
    {
        if (isPlaying)
        {
            gameTime -= Time.deltaTime;
            if (gameTime <= 0)
            {
                Debug.Log("ゲーム終了");

                SaveScore(score); //スコアをセーブ

                gameTime = 0;
                FruitUp();//ゲーム終了時にフルーツを繋いでいた場合離していなくても強制的に消す
                gameUIManager.SkillBackVisible(true);

                gameUIManager.GameFinishText();
                StartCoroutine(GameEndSelay(sceneChangeDelay));

                isPlaying = false;
            }
            timerText.text = ((int)gameTime).ToString();
        }
    }
    IEnumerator GameEndSelay(float delay) //ゲーム終了時に数秒後勝手にシーンを遷移（後々変更するかも？）
    {
        yield return new WaitForSeconds(delay);
        loadManager.LoadSceneWithStarFadeOut(0);
    }

    public void StopGameTimer(bool isPlay) //ゲームを一時停止
    {
        isPlaying = isPlay;
    }

    void LineRendererUpdate() //フルーツを繋いだ時の線の表示
    {
        if (selectFruites.Count >= 2)
        {
            lineRenderer.positionCount = selectFruites.Count;

            /*SetPosition(int index, Vector3 position);
            Vector3に型変換
            リスト(selectFruites)のindexのpositionを順番に取り出しているってこと*/
            lineRenderer.SetPositions(selectFruites.Select(fruit => fruit.transform.position).ToArray());

            lineRenderer.gameObject.SetActive(true);
        }
        else
        {
            lineRenderer.gameObject.SetActive(false);
        }
    }

    //フルーツの生成
    //count = 生成数
    void FruitSpawn(int count)
    {
        int startX = -2;
        int startY = 5;
        int x = 0;
        int y = 0;
        int maxX = 5; //最初の生成時、横に並べる個数

        for (int i = 0; i < count; i++)
        {
            Vector3 position = new Vector3(startX + x, startY + y, 0);
            GameObject fruitObject = Instantiate(fruitPrefabs[UnityEngine.Random.Range(0, fruitPrefabs.Length)], position, Quaternion.identity);
            allFruits.Add(fruitObject.GetComponent<Fruit>());

            x++;
            if (x == maxX)
            {
                x = 0;
                y++;
            }
        }
    }

    public void FruitDown(Fruit fruit)
    {
        if (!isPlaying) return;

        AudioManager.audioInstance.PlaySE(2); //つないだ最初に効果音を鳴らす

        selectFruites.Add(fruit);

        fruit.SetIsSelect(true);

        selectID = fruit.tumeData;
    }

    public void FruitEnter(Fruit fruit)
    {
        if (!isPlaying) return;
        if (fruit == null) return;
        if (selectID == null) return; //同じフルーツのID出なければ処理を終了
        if (selectID != fruit.tumeData) return; //同じフルーツのID出なければ処理を終了

        AudioManager.audioInstance.PlaySE(2); //2個目以降につないだ時に効果音を鳴らす

        if (fruit.isFruitSelect)
        {
            if (selectFruites.Count >= 2 && selectFruites[selectFruites.Count - 2] == fruit)
            {
                Fruit removeFruit = selectFruites[selectFruites.Count - 1];
                removeFruit.SetIsSelect(false);
                selectFruites.Remove(removeFruit);
            }
        }
        else
        {
            //List.Count = 要素数を取得
            float Length = (selectFruites[selectFruites.Count - 1].transform.position - fruit.transform.position).magnitude;
            if (Length < fruitConnectRange)
            {
                selectFruites.Add(fruit);
                fruit.SetIsSelect(true);
            }
        }
    }

    public void FruitUp()
    {
        if (!isPlaying) return;

        if (selectFruites.Count >= fruiteDestroyCount)
        {
            //最後のツムの位置を保存(ボムを生成する場所)
            Vector3 lastPos = selectFruites[selectFruites.Count - 1].transform.position;

            //ToList コルーチン中に元のListをClearしても安全にするため
            StartCoroutine(DestroyFruits(selectFruites.ToList(), false, lastPos));
        }
        else
        {
            foreach (Fruit fruitItem in selectFruites)
            {
                fruitItem.SetIsSelect(false);
            }
        }

        selectID = null;
        selectFruites.Clear();
    }

    public void BomDown(Vector3 center) //クラゲのスキルではここを処理している
    {
        BomDown(Bom.BombType.Normal, center);
    }

    public void BomDown(Bom.BombType bombType, Vector3 center) //それぞれのボムの処理
    {
        if (!isPlaying) return;

        //ここにボムをクリックしたときの効果音処理を書く
        AudioManager.audioInstance.PlaySE(3);

        //クラゲを生成するからのオブジェクトのz軸はクリック判定が後ろツムと重ならないようにzをマイナスにして前面に持ってくる
        //xy平面上で距離を計算したいのでzは考慮しない
        center.z = 0;

        List<Fruit> removeFruits = null;

        switch (bombType)
        {
            case Bom.BombType.Normal:
                removeFruits = NormalBomb(center);
                break;
            case Bom.BombType.Horizontal:
                Quaternion rotate = Quaternion.Euler(0, 0, 90); //90度回転
                GameObject horizontalBombEffect = Instantiate(horizontalBombEffectPrefab, center, rotate); 
                removeFruits = HorizontalBomb(center.y);
                break;
            case Bom.BombType.Vertical:
                GameObject verticalBombEffec = Instantiate(verticalBombEffecPrefab, center, Quaternion.identity);
                removeFruits = VerticalBomb(center.x);
                break;
            case Bom.BombType.Time:
                removeFruits = TimeBomb(center);
                break;
        }

        StartCoroutine(DestroyFruits(removeFruits, true, Vector3.zero)); //一気に消す
    }

    public IEnumerator DestroyFruits(List<Fruit> fruits, bool instant, Vector3 lastFruitPos, bool playSE = true)
    {
        int skillAddCount = 0;
        TumeData selectedTume = TitleSelectTumeData.selectTumeData;

        //まとめて消す用に１回だけ鳴らすフラグ
        bool hasPlaySE = false;

        foreach (Fruit fruitItem in fruits)
        {
            if (fruitItem == null) continue; //二重Destroyのエラーを防ぐ


            if (playSE)
            {
                //ツムが消えた時の効果音
                AudioManager.audioInstance.PlaySE(4); //１個ずつ鳴らす
            }
            else
            {
                if(!hasPlaySE)
                {
                    AudioManager.audioInstance.PlaySE(4); //まとめて消しで１回だけ鳴らす
                    hasPlaySE = true;
                }
                 
            }

                //ツムが消えたときのエフェクト処理
                GameObject effect = Instantiate(effectPrefab, fruitItem.transform.position, Quaternion.identity);
            Destroy(effect, effectLifeTime);

            //今消したツムがタイトルで選んだツムと同じなら
            if (fruitItem.tumeData == selectedTume)
            {
                skillAddCount++;
            }

            Destroy(fruitItem.gameObject);
            allFruits.Remove(fruitItem);


            if(!instant) //１個ずつ消すなら引数をfalse 一気にならtrue
            {
                yield return new WaitForSeconds(destroyInterval);
            }
        }

        if(!instant && fruits.Count >= bomSpawnCount) //全部消えた後にボムを生成
        {
            SpawnBomb(lastFruitPos); //最後のツムの場所でボムを生成
        }

        if (skillAddCount > 0)
        {
            gameUIManager.AddSkillCount(skillAddCount);
        }

        FruitSpawn(fruits.Count);
        AddScore(fruits.Count);
    }

    void SpawnBomb(Vector3 pos) //ボムの生成処理
    {
        int bombNumber;

        float rnd = UnityEngine.Random.value; //0.0～1.0

        if (rnd < normalBombRate) //normalBombRateの確率でノーマルボム
        {
            bombNumber = 0;
        }
        else //残り50パーセントを他のボムに
        {
            bombNumber = UnityEngine.Random.Range(1, bombType.Length);
        }

        //繋げたフルーツの最後の場所にボムを生成
        Instantiate(bombType[bombNumber], pos, Quaternion.identity);
    }

    List<Fruit> NormalBomb(Vector3 center) //ノーマルボム
    {
        List<Fruit> removeFruits = new List<Fruit>();

        foreach (Fruit fruitItem in allFruits)
        {
            float Length = (fruitItem.transform.position - center).magnitude;

            if (Length < bomDestroyRange)
            {
                removeFruits.Add(fruitItem);
            }
        }
        return removeFruits;
    }

    List<Fruit> HorizontalBomb(float yPos) //横一列に消えるボム
    {
        List<Fruit> removeFruits = new List<Fruit>();

        foreach (Fruit fruit in allFruits)
        {
            //ツムのy座標とボムのy座標のずれを計算
            if (Mathf.Abs(fruit.transform.position.y - yPos) < 0.3f)
            {
                removeFruits.Add(fruit);
            }
        }
        return removeFruits;
    }

    List<Fruit> VerticalBomb(float xPos) //縦一列に消えるボム
    {
        List<Fruit> removeFruits = new List<Fruit>();

        foreach (Fruit fruit in allFruits)
        {
            //ツムのx座標とボムのx座標のずれを計算
            if (Mathf.Abs(fruit.transform.position.x - xPos) < 0.3f)
            {
                removeFruits.Add(fruit);
            }
        }
        return removeFruits;
    }

    List<Fruit> TimeBomb(Vector3 center) //タイムボム
    {
        List<Fruit> removeFruits = NormalBomb(center);

        gameTime += addGameTimer;

        gameUIManager.RestartTimerTween();

        TimerBombEvent?.Invoke(); //GameUIManagerの法にイベントを渡して生成処理をしている

        return removeFruits;
    }

    void AddScore(int fruitScore) //繋ぐ長さ(チェーン数)によってスコアを上げる
    {
        int beforeScore = score;

        score += (int)(fruitScore * 100 * (1 + fruitScore - 3) * 0.1f);
        //テキストをアニメーション
        scoreText.DOCounter(beforeScore, score, addScoreDuration).SetEase(Ease.OutCubic);
    }

    public void AllFruits() //GameUIManagerでシャッフルをするために全フルーツを取得
    {
        foreach (Fruit fruit in allFruits)
        {
            fruit.Shuffle();
        }
    }

    public void SetTouch(bool canTouch) //ツムを選択できるか
    {
        CanTouch = canTouch;
    }

    public void MoonSkill(int destroyCount) //月のスキル呼び出し
    {
        StartCoroutine(MoonSkillCoroutine(destroyCount));
    }

    public IEnumerator MoonSkillCoroutine(int destroyCount) //月のスキル処理
    {
        //ランダムにツムを選ぶ
        List<Fruit> targets = allFruits
            .OrderBy(x =>  UnityEngine.Random.value)
            .Take(destroyCount)
            .ToList();

        //選ばれたツムをすべて選択状態にする
        foreach(Fruit fruit in targets)
        {
            fruit.SetIsSelect(true); //ツムを選択状態可視化
        }

        //ランダムに選ばれたツムを視覚的にを見せる時間
        yield return new WaitForSeconds(0.3f);

        StartCoroutine(DestroyFruits(targets, true, Vector3.zero, false));
    }

    public static class RankingKeys //ランキングキーの名前
    {
        public const string rank1Key = "Rank1";
        public const string rank2Key = "Rank2";
        public const string rank3Key = "Rank3";
    }

    public void SaveScore(int newScore) //ランキングセーブ
    {
        int rank1 = PlayerPrefs.GetInt(RankingKeys.rank1Key, 0);
        int rank2 = PlayerPrefs.GetInt(RankingKeys.rank2Key, 0);
        int rank3 = PlayerPrefs.GetInt(RankingKeys.rank3Key, 0);

        int[] beforeRank = { rank1, rank2, rank3 };

        int[] ranks = { rank1, rank2, rank3, newScore };

        //配列を昇格ソート
        Array.Sort(ranks);

        //配列の順序を反転
        Array.Reverse(ranks);

        rank1 = ranks[0];
        rank2 = ranks[1];
        rank3 = ranks[2];

        PlayerPrefs.SetInt(RankingKeys.rank1Key, rank1);
        PlayerPrefs.SetInt(RankingKeys.rank2Key, rank2);
        PlayerPrefs.SetInt(RankingKeys.rank3Key, rank3);
        PlayerPrefs.Save();

        //ランキング変動チェック
        bool isRankingChange = beforeRank[0] != rank1 || beforeRank[1] != rank2 || beforeRank[2] != rank3;

        if(isRankingChange) //ランキングが入れ替わっていたら
        {
            Debug.Log("ランキングが入れ替わりました");
            GameResultDat.isRankingChanged = isRankingChange;
        }
    }
}

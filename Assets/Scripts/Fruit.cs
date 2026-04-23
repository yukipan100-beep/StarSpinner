using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    [SerializeField] GameObject effectPrefab;
    [Header("ツムデータ")]
    public TumeData tumeData;

    [SerializeField] GameObject SelectSprite;

    public bool isFruitSelect { get; private set; } //選択状態

    [SerializeField] int force = 10;
    Rigidbody2D rb2D;

    public bool hasDestroy = false;
    public int Shufflemove_X = 10;
    private void OnMouseDown()
    {
        if (!LevelManager.Instance.CanTouch) return;
        LevelManager.Instance.FruitDown(this);

        Debug.Log("選択しました");
    }

    private void OnMouseEnter() //画像内にマウスが入ったとき
    {
        if (!LevelManager.Instance.CanTouch) return;
        LevelManager.Instance.FruitEnter(this);
    }

    private void OnMouseUp()
    {
        if (!LevelManager.Instance.CanTouch) return;
        LevelManager.Instance.FruitUp();
    }

    public void SetIsSelect(bool isSelect) //選択状態
    {
        isFruitSelect = isSelect;
        SelectSprite.SetActive(isSelect);
    }
    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    public void Shuffle() //シャッフルボタンを押された時の処理
    {
        if (!LevelManager.Instance.isPlaying) return; //ゲーム終了後押せなくする

        int rnd = Random.Range(-Shufflemove_X, Shufflemove_X); //X方向に飛ぶ強さをランダムに

        rb2D.velocity = new Vector2(rnd, force);
        Debug.Log("シャッフル");
    }
}

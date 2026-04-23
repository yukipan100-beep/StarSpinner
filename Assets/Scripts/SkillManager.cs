using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    List<Fruit> hitFruits = new List<Fruit>();

    [Header("蝶スキル")]
    [SerializeField] GameObject circleTumePrefab;

    [Header("花スキル")]
    [SerializeField] GameObject flowerTumePrefab;

    [Header("クラゲスキル")]
    [SerializeField] GameObject jellyFishSkill;
    [SerializeField] Transform[] jellyFishSpawnPos; //クラゲの生成
    private int jellyfishRemaining; //生成したクラゲの数を管理

    [Header("月スキル")]
    [SerializeField] GameObject moonTumePrefab;
    [SerializeField] Vector3 moonSpawnPos = new Vector3(0, 8, 0);

    [Header("クジラスキル")]
    [SerializeField] GameObject whaleTumePrefab;

    public void UseSkill(TumeData tumeData)
    {
        Debug.Log("スキル発動");
        hitFruits.Clear();

        LevelManager.Instance.SetTouch(false); //スキル中触れられなくする

        switch (tumeData.skillType) //スクリプタブルオブジェクトから参照
        {
            case TumeData.SkillType.蝶:
                Debug.Log("蝶のスキル発動");
                Instantiate(circleTumePrefab, transform.position, Quaternion.identity); //蝶スキル
                AudioManager.audioInstance.PlaySE(9);
                break;
            case TumeData.SkillType.花:
                Debug.Log("花のスキル発動");
                Instantiate(flowerTumePrefab, transform.position, Quaternion.identity); //花スキル
                AudioManager.audioInstance.PlaySE(10);
                break;
            case TumeData.SkillType.クラゲ:
                Debug.Log("クラゲのスキル発動");
                JellyFishSkill();　//クラゲスキル
                break;
            case TumeData.SkillType.月:
                Debug.Log("月のスキル発動");
                Instantiate(moonTumePrefab, moonSpawnPos, Quaternion.identity); //月スキル
                AudioManager.audioInstance.PlaySE(8); //月スキルのSE
                break;
            case TumeData.SkillType.クジラ:
                Debug.Log("クジラのスキル発動");
                Instantiate(whaleTumePrefab, transform.position, Quaternion.identity); //クジラスキル
                AudioManager.audioInstance.PlaySE(6); //クジラの鳴き声SE
                break;
            default:
                Debug.Log("スキル番号がありません");
                break;
        }
    }

    void JellyFishSkill() //クラゲのスキル(生成)
    {
        jellyfishRemaining = jellyFishSpawnPos.Length;

        for (int i = 0; i < jellyFishSpawnPos.Length; i++)
        {
            Instantiate(jellyFishSkill, jellyFishSpawnPos[i].position, Quaternion.identity); //クラゲスキル

        }
    }

    public void OnJellyFishClicked() //生成したクラゲをクリックした時
    {
        jellyfishRemaining--;

        if (jellyfishRemaining <= 0)
        {
            EndJellyFishSkill();
        }
    }

    void EndJellyFishSkill() //クラゲのスキルが終わったとき　
    {
        LevelManager.Instance.SetTouch(true); //ツムを触れるようにする
        GameUIManager gameUIManager = FindObjectOfType<GameUIManager>();
        gameUIManager.SkillBackVisible(false);
        Debug.Log("<color = blue> クラゲのスキル終了</color>");
    }
}

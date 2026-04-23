using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tume/TumeSkillData")]
public class TumeData : ScriptableObject
{
    public enum SkillType
    {
        蝶,
        花,
        クラゲ,
        クジラ,
        月
    }

    [Header("スキルタイプ")]
    public SkillType skillType;

    [Header("UI表示")]
    public Sprite tumeSprite;

    [TextArea]
    public string tumeExplanation;

    [Header("スキルに必要なツムの数")]
    public int skillNeedCount; //スキルを使うのに必要なツムの数
}

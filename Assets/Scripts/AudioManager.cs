using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager audioInstance { get; private set; } //æ“¾ê—p

    [SerializeField] AudioMixer audioMixer;
    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioSource seSource;
    [SerializeField] AudioClip[] seClips;
    [SerializeField] float startBGMVolume = 0.5f;
    [SerializeField] float startSEVolume = 0.5f;

    [SerializeField] Slider bgmSlider;
    [SerializeField] Slider seSlider;

    string bgmName = "BGM";
    string seName = "SE";

    static float bgmVolume;
    static float seVolume;
    static bool isFirstSetUp = false; //‰¹—Ê‚Ì‰Šúİ’è‚ğ‚P‰ñ‚É§ŒÀ

    private void Awake()
    {
        audioInstance = this;
    }
    private void Start()
    {
        bgmSlider.onValueChanged.AddListener(SetBGM); 
        seSlider.onValueChanged.AddListener(SetSE);

        if(!isFirstSetUp)
        {
            bgmSlider.value = startBGMVolume; //Slider‚É‰Šú‰¹—Ê‚ğİ’è‚·‚é
            bgmVolume = startBGMVolume;

            seSlider.value = startSEVolume; //Slider‚É‰Šú‰¹—Ê‚ğİ’è‚·‚é
            seVolume = startSEVolume;

            isFirstSetUp = true;
        }

        bgmSlider.value = bgmVolume;
        seSlider.value = seVolume;

        SetBGM(bgmVolume);
        SetSE(seVolume);
    }

    public void SetBGM(float bgmValue)
    {
        bgmVolume = bgmValue;

        audioMixer.SetFloat(bgmName, Mathf.Log10(bgmValue) * 20);
        bgmSource.volume = bgmValue;
    }
    public void SetSE(float seValue)
    {
        seVolume = seValue;

        audioMixer.SetFloat(seName, Mathf.Log10(seValue) * 20);
        seSource.volume = seValue;
    }

    public void PlaySE(int index)
    {
        seSource.PlayOneShot (seClips[index]);
    }
}

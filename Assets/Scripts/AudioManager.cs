using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;


public class AudioManager : MonoBehaviour
{
    public GameObject AudioSourcePrefab;
    public int CountAudioClip = 16;
    private AudioSource[] audioSource;
    public List<AudioClip> audioClip;


    private int index;

    void Awake()
    {
        audioSource = new AudioSource[CountAudioClip];
        SpawnAudioClips();
        index = 0;
    }

    private void SpawnAudioClips()
    {
        for (int i = 0; i < CountAudioClip; i++)
        {
            AudioSource source = Instantiate(AudioSourcePrefab, Vector3.zero, Quaternion.identity, transform).GetComponent<AudioSource>();
            audioSource[i] = source;
        }
    }

    public void PlaySound()
    {
        if (index >= CountAudioClip) index = 0;

        audioSource[index].PlayOneShot(audioClip[Random.Range(0, audioClip.Count)], 1);
        index++;
    }

}

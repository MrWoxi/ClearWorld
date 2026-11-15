using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;
using System;
using Random = UnityEngine.Random;

public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private GameObject AudioSourcePrefab;
    [SerializeField] private int CountAudioSource = 16;
    [Header("Voxel")]
    [SerializeField] private SoundGroup buildVoxel;
    [SerializeField] private SoundGroup destroyVoxel;
    [SerializeField] private SoundGroup landVoxel;

    [Header("Structure")]
    [SerializeField] private SoundGroup selectCell;
    [SerializeField] private SoundGroup startBuild;
    [SerializeField] private SoundGroup endBuild;

    [Header("Platform")]
    [SerializeField] private SoundGroup selectPlatformCell;
    [SerializeField] private SoundGroup spawnPlatform;

    [Header("UI")]
    [SerializeField] private SoundGroup error;
    [SerializeField] private SoundGroup uiClick;
    [SerializeField] private SoundGroup uiHover;

    [Header("Background")]
    [SerializeField] private AudioSource ambientSource;
    [SerializeField] private AudioSource musicSource;

    private AudioSource[] audioSource;



    protected override void Awake()
    {
        base.Awake();
        if (Main != this) return;

        audioSource = new AudioSource[CountAudioSource];
        SpawnAudioClips();
    }

    private void SpawnAudioClips()
    {
        for (int i = 0; i < CountAudioSource; i++)
        {
            AudioSource source = Instantiate(AudioSourcePrefab, Vector3.zero, Quaternion.identity, transform).GetComponent<AudioSource>();
            audioSource[i] = source;
        }
    }

    public void PlaySoundBuildVoxel(float multiplierVolume = 1f, Vector3 pos = new Vector3(), bool is3D = false) => PlaySound(buildVoxel, multiplierVolume, pos, is3D);
    public void PlaySoundDestroyVoxel(float multiplierVolume = 1f, Vector3 pos = new Vector3(), bool is3D = false) => PlaySound(destroyVoxel, multiplierVolume, pos, is3D);
    public void PlaySoundSelectCell() => PlaySound(selectCell);
    public void PlaySoundStartBuild() => PlaySound(startBuild);
    public void PlaySoundEndBuild() => PlaySound(endBuild);
    public void PlaySoundSelectPlatformCell() => PlaySound(selectPlatformCell);
    public void PlaySoundSpawnPlatform() => PlaySound(spawnPlatform);

    public void PlaySoundError() => PlaySound(error);
    public void PlaySoundLandVoxel() => PlaySound(landVoxel);
    public void PlaySoundUiClick() => PlaySound(uiClick);
    public void PlaySoundUiHover() => PlaySound(uiHover);

    public void PlayAmbient(AudioClip clip) => PlayLoop(ambientSource, clip);
    public void StopAmbient() => ambientSource.Stop();
    public void PlayMusic(AudioClip clip) => PlayLoop(musicSource, clip);
    public void StopMusic() => musicSource.Stop();

    private void PlayLoop(AudioSource source, AudioClip clip)
    {
        if (source == null || clip == null) return;
        if (source.isPlaying && source.clip == clip) return;

        source.clip = clip;
        source.loop = true;
        source.Play();
    }


    private void PlaySound(SoundGroup soundGroup, float multiplierVolume = 1f, Vector3 pos = new Vector3(), bool is3D = false)
    {
        if (soundGroup.clips == null || soundGroup.clips.Count == 0) return;
        for (int i = 0; i < CountAudioSource; i++)
        {

            if (audioSource[i].isPlaying) continue;
            audioSource[i].spatialBlend = Convert.ToInt32(is3D);
            audioSource[i].transform.position = pos;
            audioSource[i].pitch = soundGroup.GetPitch();
            audioSource[i].PlayOneShot(soundGroup.GetAudioClip(), soundGroup.GetVolume() * multiplierVolume);
            break;
        }

    }
}

[System.Serializable]
public class SoundGroup
{
    [Header("Clip")]
    [SerializeField] private bool isRandomClips = true;
    [SerializeField] public List<AudioClip> clips;

    [Header("Volume")]
    [SerializeField] private bool isRandomVolume = true;
    [SerializeField] private float minVolume = 0.5f;
    [SerializeField] private float maxVolume = 1f;


    [Header("Random Pitch")]
    [SerializeField] private bool isRandomPitch = true;
    [SerializeField] private float minPitch= 0.95f;
    [SerializeField] private float maxPitch = 1.0f;
    
    [Header("Combo Pitch")]
    [SerializeField] private float maxComboPitchLimit = 1.7f;
    [SerializeField] private float minComboPitchLimit = 0.3f;
    [SerializeField] private float comboResetTime = 1.5f;
    [SerializeField] private float stepPitch = -0.05f;
    private float lastPitchComboTime = float.NegativeInfinity;
    private int indexComboPitch = 0;

    private int index = 0;
    public int Index
    {
        get { return index; }
        set 
        { 
            if(value < clips.Count)
            {
                index = value;
            }
            else
            {
                index = 0;
            }
        }
    }
    public AudioClip GetAudioClip() 
    {
        if (isRandomClips)
        {
            return clips[Random.Range(0, clips.Count)];
        }
        else
        {
            return clips[Index++];
        }
    }

    public float GetPitch()
    {
        if (isRandomPitch)
        {
            return Random.Range(minPitch,maxPitch);
        }
        else
        {
            
            float now = Time.unscaledTime;

            if(now - lastPitchComboTime < comboResetTime)
            {
                indexComboPitch++;
            }
            else
            {
                indexComboPitch = 0;
            }
            lastPitchComboTime = now;
            float returnPitch = Mathf.Clamp(1 + stepPitch * indexComboPitch, minComboPitchLimit, maxComboPitchLimit);

            return returnPitch;
        }
    }
    public float GetVolume()
    {
        if (isRandomVolume)
        {
            return Random.Range(minVolume, maxVolume);
        }
        else
        {
            return 1F;
        }
    }
}
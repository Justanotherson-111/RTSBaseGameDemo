using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; set; }

    [Header("Infantry")]
    private AudioSource infantryAttackChannel;
    public AudioClip infantryAttackClip;
    [Header("Unit")]
    public int poolSize = 3;
    private int unitCurrentPoolIndex = 0;
    private int constructCurrentPoolIndex = 0;
    private AudioSource[] unitVoiceChannelPool;
    public AudioClip[] unitCommandSounds;
    public AudioClip[] unitSelectSounds;

    [Header("Buildings")]
    private AudioSource[] constructBuildingChannelPool;
    private AudioSource destructBuildingChannel;
    private AudioSource extraBuildingChannel;
    public AudioClip constructBuildingClip;
    public AudioClip destructBuildingClip;
    public AudioClip extraBuildingClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
        infantryAttackChannel = gameObject.AddComponent<AudioSource>();
        // infantryAttackChannel.volume = 1f;
        // infantryAttackChannel.playOnAwake = false;

        constructBuildingChannelPool = new AudioSource[poolSize];
        // constructBuildingChannel.volume = 1f;
        // constructBuildingChannel.playOnAwake = false;


        destructBuildingChannel = gameObject.AddComponent<AudioSource>();
        // destructBuildingChannel.volume = 1f;
        // destructBuildingChannel.playOnAwake = false;


        extraBuildingChannel = gameObject.AddComponent<AudioSource>();
        // extraBuildingChannel.volume = 1f;
        // extraBuildingChannel.playOnAwake = false;

        // Create array of audio sources with a "poolsize"
        unitVoiceChannelPool = new AudioSource[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            unitVoiceChannelPool[i] = gameObject.AddComponent<AudioSource>();
            constructBuildingChannelPool[i] = gameObject.AddComponent<AudioSource>();
        }

    }

    public void PlayInfantryAttackSound()
    {
        if (infantryAttackChannel.isPlaying == false)
        {
            infantryAttackChannel.PlayOneShot(infantryAttackClip);
        }
    }
    public void PlayBuildingSellingSound()
    {
        if (extraBuildingChannel != null && extraBuildingChannel.isPlaying == false)
        {
            extraBuildingChannel.PlayOneShot(extraBuildingClip);
        }
    }
    public void PlayBuildingConstructionSound()
    {
        constructBuildingChannelPool[constructCurrentPoolIndex].PlayOneShot(constructBuildingClip);

        constructCurrentPoolIndex = (constructCurrentPoolIndex + 1) % poolSize;
    }
    public void PlayBuildingDestructionSound()
    {
        if (destructBuildingChannel.isPlaying == false)
        {
            destructBuildingChannel.PlayOneShot(destructBuildingClip);
        }
    }

    public void PlayUnitSelectionSound()
    {
        AudioClip randClip = unitSelectSounds[Random.Range(0, unitSelectSounds.Length)];

        unitVoiceChannelPool[unitCurrentPoolIndex].PlayOneShot(randClip);

        unitCurrentPoolIndex = (unitCurrentPoolIndex + 1) % poolSize;
    }

    public void PlayUnitCommandSound()
    {
        AudioClip randClip = unitCommandSounds[Random.Range(0, unitCommandSounds.Length)];

        unitVoiceChannelPool[unitCurrentPoolIndex].PlayOneShot(randClip);

        unitCurrentPoolIndex = (unitCurrentPoolIndex + 1) % poolSize;
    }

}

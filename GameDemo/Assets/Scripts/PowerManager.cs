using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class PowerManager : MonoBehaviour
{
    public static PowerManager Instance { get; private set; }

    public int totalPower; // Produced power
    public int powerUsage; // Consumed power

    [SerializeField] private Image sliderFill;
    [SerializeField] private Slider powerSlider;

    public AudioClip powerAddedClip;
    public AudioClip powerInsufficientClip;

    private AudioSource powerAudioSource;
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
        powerAudioSource = gameObject.AddComponent<AudioSource>();
    }

    public void AddPower(int amount) // Constructing new producing building
    {
        PlayPowerAddedSound();
        totalPower += amount;
        UpdatePowerUI();
    }
    public void ConsumePower(int amount) // Constructing new consumming building
    {
        powerUsage += amount;
        UpdatePowerUI();
        if (IsInsufficientPower())
        {
            PlayPowerInsufficientSound();
        }
    }
    public void RemovePower(int amount) // Destroy new producing building
    {
        totalPower -= amount;
        UpdatePowerUI();
        if (IsInsufficientPower())
        {
            PlayPowerInsufficientSound();
        }
    }
    public void ReleasePower(int amount) // Destroy new consumming building
    {
        powerUsage -= amount;
        UpdatePowerUI();
    }
    private bool IsInsufficientPower()
    {
        return CalculateAvailablePower() <= 0;
    }

    private void UpdatePowerUI()
    {
        int availablePower = totalPower - powerUsage;
        if (availablePower > 0)
        {
            sliderFill.gameObject.SetActive(true);
        }
        else
        {
            sliderFill.gameObject.SetActive(false);
        }

        if (powerSlider != null)
        {
            powerSlider.maxValue = totalPower;
            powerSlider.value = totalPower - powerUsage;
        }
    }
    public int CalculateAvailablePower()
    {
        return totalPower - powerUsage;
    }

    public void PlayPowerAddedSound()
    {
        powerAudioSource.PlayOneShot(powerAddedClip);
    }
    public void PlayPowerInsufficientSound()
    {
        if (powerAudioSource && powerInsufficientClip)
        {
            Debug.Log("PlayPowerInsufficientSound");
            powerAudioSource.PlayOneShot(powerInsufficientClip);
        }
        else
        { 
            Debug.Log("Missing audio source or audio clip");
        }
    }
}

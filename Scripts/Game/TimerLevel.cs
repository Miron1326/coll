using System;
using UnityEngine;
using UnityEngine.UI;

public class TimerLevel : MonoBehaviour
{
    [SerializeField] private Text TimerText;
    private float Times;
    private int minuts;

    private void Start()
    {
        PlayerEvents.OnPlayerDeath += Restart;
    }

    void Update()
    {
        Times += Time.deltaTime;
        string MinutsText = minuts < 10 ? $"0{minuts}" : $"{minuts}";
        string SecondsText = Times < 10 ? $"0{Times:0}" : $"{Times:0}";

        if ( Times > 60 )
        {
            minuts++;
            Times = 0;
        }

        TimerText.text = $"Прошло времени {MinutsText}:{SecondsText} ";
    }

    void Restart()
    {
        Times = 0;
    }

    private void OnDisable()
    {
        PlayerEvents.OnJump -= Restart;
    }
}

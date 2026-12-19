using System;
using DesignPatterns.CreationalPatterns;
using TMPro;
using UnityEngine;

public class Fastest : Singleton<Fastest>
{
    public TextMeshProUGUI txt_hs;
    public void UpdateFastest(float time_s)
    {
        TimeSpan t = TimeSpan.FromSeconds(time_s);
        txt_hs.text = $"{t:mm\\:ss\\:ff}";
        Debug.Log("Updated hs ui");
    }

}

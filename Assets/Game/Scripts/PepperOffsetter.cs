using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PepperOffsetter : MonoBehaviour
{
    public float timeOffset;
    public List<Animator> animators;
    public string animName;

    private void Start()
    {
        timeOffset = 1.0f / animators.Count;
        for (int i = 0; i < animators.Count; i++)
        {
            float indivTimeOffset = i * timeOffset;
            float overshoot = indivTimeOffset - 1.0f;
            float actualOffset = indivTimeOffset;

            if (overshoot > 0.0f)
            {
                animators[i].Play(animName, 0, actualOffset);
            }
            else
            {
                animators[i].Play(animName, 0,0 + overshoot);
            }
        }
    }
}

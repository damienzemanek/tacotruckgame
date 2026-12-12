using System;
using UnityEngine;

public class BilboardText : MonoBehaviour
{
    Transform targ => PlayerController.Instance.camTransform;
    void FixedUpdate() => transform.LookAt(transform.position + targ.forward, targ.up);
}

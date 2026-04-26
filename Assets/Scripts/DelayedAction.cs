using System;
using System.Collections;
using UnityEngine;

public class DelayedAction : MonoBehaviour
{
    public Action delayedAction;
    public DelayedAction()
    {
    }
    public void DoDelayAction(float delayTime)
    {
        StartCoroutine(DelayAction(delayTime));
    }

    IEnumerator DelayAction(float delayTime)
    {
        //Wait for the specified delay time before continuing.
        yield return new WaitForSeconds(delayTime);

        delayedAction.Invoke();
    }
}

using System.Runtime.InteropServices;
using UnityEngine;

public class ScoreBridge : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SendScoreToSite(string score);
#endif

    public void PublishScore(int score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendScoreToSite(score.ToString());
#else
        Debug.Log($"[Editor Mock] Score published: {score}");
#endif
    }
}
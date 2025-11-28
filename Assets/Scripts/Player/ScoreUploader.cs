using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class ScoreUploader : MonoBehaviour
{
    public static ScoreUploader Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ⭐ Correct method name
    public void UploadScore(string wallet, int score)
    {
        StartCoroutine(Send(wallet, score));
    }

    private IEnumerator Send(string wallet, int score)
    {
        string url = "https://somnia-leaderboard-one.vercel.app/api/publish";

        // ⭐ ScorePayload FIXED (now included)
        ScorePayload payload = new ScorePayload
        {
            player = wallet,
            score = score
        };

        string json = JsonUtility.ToJson(payload);
        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        UnityWebRequest www = new UnityWebRequest(url, "POST");
        www.uploadHandler = new UploadHandlerRaw(body);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");

        Debug.Log("📤 Sending JSON: " + json);

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✅ SCORE UPLOADED!");
            FindObjectOfType<LeaderboardManager>().RefreshLeaderboard();
        }
            

        else
        {
            Debug.LogError("❌ Upload failed: " + www.error);
            Debug.LogError("SERVER: " + www.downloadHandler.text);
        }
    }
}

// ⭐ FIX: Payload class added here
[System.Serializable]
public class ScorePayload
{
    public string player;
    public int score;
}

using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine;
using System.Collections.Generic;  // <== missing
using System;                      // <== needed for Action<>

public class FirestoreWalletScore : MonoBehaviour
{
    [Header("Firestore Settings")]
    [SerializeField] private string projectId = "unityleaderboard-74f00"; // ⚠️ replace with your project id
    private string baseUrl => $"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents";

    public static FirestoreWalletScore Instance;
    public static event Action OnScoreUploaded; // 🔥 Event for successful uploads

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

    /// <summary>
    /// Save wallet + score (creates or updates only if higher)
    /// </summary>
    public void SaveWalletAndScore(string walletAddress, int newScore)
    {
        if (string.IsNullOrEmpty(walletAddress))
        {
            Debug.LogError("❌ Wallet address is null or empty!");
            return;
        }

        StartCoroutine(UploadScoreRoutine(walletAddress, newScore));
    }

    private IEnumerator UploadScoreRoutine(string wallet, int newScore)
    {
        // 🔹 Step 1: Try to fetch existing document (to check for old score)
        string getUrl = $"{baseUrl}/leaderboard/{wallet}";
        UnityWebRequest getReq = UnityWebRequest.Get(getUrl);
        yield return getReq.SendWebRequest();

        int oldScore = 0;
        bool docExists = false;

        if (getReq.result == UnityWebRequest.Result.Success)
        {
            docExists = true;
            string json = getReq.downloadHandler.text;

            if (json.Contains("\"integerValue\":"))
            {
                string s = json.Split(new string[] { "\"integerValue\": \"" }, StringSplitOptions.None)[1].Split('"')[0];
                int.TryParse(s, out oldScore);
            }
        }

        // 🔹 Skip if newScore is lower or equal
        if (docExists && newScore <= oldScore)
        {
            Debug.Log($"⚠️ Not updating: {wallet} already has higher or equal score ({oldScore}).");
            yield break;
        }

        // 🔹 Step 2: Prepare JSON body
        string bodyJson = $@"{{
          ""fields"": {{
            ""wallet"": {{ ""stringValue"": ""{wallet}"" }},
            ""score"": {{ ""integerValue"": {newScore} }},
            ""updatedAt"": {{ ""timestampValue"": ""{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}"" }}
          }}
        }}";

        // 🔹 Step 3: Choose method (POST for new, PATCH for existing)
        string postUrl = $"{baseUrl}/leaderboard?documentId={wallet}";
        string patchUrl = $"{baseUrl}/leaderboard/{wallet}";

        UnityWebRequest req = docExists
            ? new UnityWebRequest(patchUrl, "PATCH")
            : new UnityWebRequest(postUrl, "POST");

        byte[] bodyRaw = Encoding.UTF8.GetBytes(bodyJson);
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        // 🔹 Step 4: Send request
        yield return req.SendWebRequest();

        // 🔹 Step 5: Handle result
        if (req.result == UnityWebRequest.Result.Success)
        {
            Debug.Log($"✅ Firestore score saved successfully for {wallet} → {newScore}");

            // 🔥 Trigger the leaderboard refresh event
            OnScoreUploaded?.Invoke();
        }

        else
        {
            Debug.LogError($"❌ Failed to upload score: {req.error}\n{req.downloadHandler.text}");
        }
    }

    // 🔹 Fetch Top N scores from Firestore leaderboard
    public IEnumerator FetchLeaderboard(int limit, Action<List<(string wallet, int score)>> onResult)
    {
        string url = $"{baseUrl}:runQuery";

        string queryJson = $@"{{
        ""structuredQuery"": {{
            ""from"": [{{""collectionId"": ""leaderboard""}}],
            ""orderBy"": [{{""field"": {{""fieldPath"": ""score""}}, ""direction"": ""DESCENDING""}}],
            ""limit"": {limit}
        }}
    }}";

        UnityWebRequest req = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(queryJson);
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("❌ Leaderboard fetch failed: " + req.error);
            onResult?.Invoke(null);
            yield break;
        }

        var json = req.downloadHandler.text;
        List<(string wallet, int score)> entries = new List<(string wallet, int score)>();

        // crude but effective parsing (no JSON lib needed)
        string[] docs = json.Split(new string[] { "\"document\": {" }, StringSplitOptions.None);
        foreach (var doc in docs)
        {
            if (doc.Contains("\"wallet\"") && doc.Contains("\"score\""))
            {
                try
                {
                    string wallet = doc.Split(new string[] { "\"stringValue\": \"" }, StringSplitOptions.None)[1].Split('"')[0];
                    string scoreStr = doc.Split(new string[] { "\"integerValue\": \"" }, StringSplitOptions.None)[1].Split('"')[0];
                    int.TryParse(scoreStr, out int score);
                    entries.Add((wallet, score));
                }
                catch { }
            }
        }

        onResult?.Invoke(entries);
    }

}

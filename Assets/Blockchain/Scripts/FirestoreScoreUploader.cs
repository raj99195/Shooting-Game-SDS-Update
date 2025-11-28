using UnityEngine;

public class FirestoreScoreUploader : MonoBehaviour
{
    private void Start()
    {
        // Retrieve saved wallet
        string walletAddress = PlayerPrefs.GetString("WalletAddress");
        if (string.IsNullOrEmpty(walletAddress))
        {
            Debug.LogError("❌ No wallet found. Go back to wallet scene first!");
            return;
        }

        // Get current high score
        int currentScore = Mathf.RoundToInt(ScoreManagerScript.ScorePoints);
        Debug.Log($"🚀 Uploading {currentScore} for wallet {walletAddress}");

        // Send to Firestore
        FirestoreWalletScore.Instance.SaveWalletAndScore(walletAddress, currentScore);
    }
}

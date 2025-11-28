using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int myHealth;
    public TextMeshProUGUI HealthText;
    public GameObject[] HealthBars;

    public GameObject EndScreen;
    public GameObject PlayerUI;

    void Update()
    {
        HealthControl();
    }

    public void HealthControl()
    {
        HealthText.text = "Health: " + myHealth;

        if (myHealth == 3)
        {
            HealthBars[0].SetActive(true);
            HealthBars[1].SetActive(true);
            HealthBars[2].SetActive(true);
        }

        if (myHealth == 2)
        {
            HealthBars[0].SetActive(true);
            HealthBars[1].SetActive(true);
            HealthBars[2].SetActive(false);
        }

        if (myHealth == 1)
        {
            HealthBars[0].SetActive(true);
            HealthBars[1].SetActive(false);
            HealthBars[2].SetActive(false);
        }

        if (myHealth <= 0)
        {
            foreach (var bar in HealthBars)
                bar.SetActive(false);

            EndScreen.SetActive(true);
            PlayerUI.SetActive(false);
            Cursor.visible = true;

            // 🔥 Upload BEFORE destroying the player
            UploadFinalScore();

            Destroy(gameObject);
        }
    }

    private void UploadFinalScore()
    {
        string wallet = PlayerPrefs.GetString("WalletAddressRaj");

        if (string.IsNullOrEmpty(wallet))
        {
            Debug.LogError("❌ No wallet saved!");
            return;
        }

        int finalScore = Mathf.RoundToInt(ScoreManagerScript.ScorePoints);
        Debug.Log($"🏁 Uploading final score: {finalScore} for wallet: {wallet}");

        // 🚀 Use persistent uploader, not this script
        ScoreUploader.Instance.UploadScore(wallet, finalScore);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            myHealth -= 1;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            myHealth -= 1;
        }
    }
}

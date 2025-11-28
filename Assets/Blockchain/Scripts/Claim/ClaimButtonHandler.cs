using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DD.Web3
{
    public class ClaimButtonHandler : MonoBehaviour
    {
        public Button[] claimButtons;  // All claim buttons
        [SerializeField] private TextMeshProUGUI scoreText; // Single score text
        [SerializeField] private int claimAmount = 0;
       
        private void Start()
        {
            foreach (var claimButton in claimButtons)
            {
                claimButton.onClick.AddListener(OnClaimButtonClicked);
            }
        }

        private void OnClaimButtonClicked()
        {


            if (scoreText != null)
            {
                string rawText = scoreText.text.Replace("Score:", "").Trim();
                if (int.TryParse(rawText, out int score))
                {
                    claimAmount = score;
                }
                else
                {
                    Debug.LogWarning($"Invalid score text: {scoreText.text}");
                    return;
                }
            }


            // Blockchain flow
            if (BlockchainManager.Instance != null)
            {
                HandleClaimFlow();
            }
            else
            {
                Debug.Log("Blockchain or Wallet is not being used!");
            }
        }

        private void HandleClaimFlow()
        {
            BlockchainManager.Instance.connectionManager.ClaimDropERC20(claimAmount, (result) =>
            {
                if (result)
                    OnTransactionSuccessful();
                else
                    OnTransactionFailed();
            });
        }

        private void OnTransactionSuccessful()
        {
            Debug.Log("Transaction successful.");
            BlockchainManager.Instance.connectionManager.ShowLoadingScreen(false);
           
            foreach (var btn in claimButtons)
                btn.gameObject.SetActive(false);
        }

        private void OnTransactionFailed()
        {
            Debug.Log("Transaction failed.");
            
            BlockchainManager.Instance.connectionManager.ShowLoadingScreen(false);
        }

        private void OnDestroy()
        {
            foreach (var claimButton in claimButtons)
            {
                claimButton.onClick.RemoveAllListeners();
            }
        }
    }
}

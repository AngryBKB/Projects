using Framework.Core;
using TMPro;
using UnityEngine;

namespace Examples
{
    public class MainPlayerUI : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI nameTxt;
        
        [SerializeField]
        private TextMeshProUGUI levelTxt;
        
        [SerializeField]
        private TextMeshProUGUI idTxt;
        
        private void Awake()
        {
            UpdatePlayerInfo();
        }

        private void UpdatePlayerInfo()
        {
            UpdatePlayerLevel();
            UpdatePlayerName();
            UpdatePlayerID();
        }

        private void UpdatePlayerLevel()
        {
            levelTxt.text = StringUtility.ToString(Player.current.level);
        }
        
        private void UpdatePlayerName()
        {
            nameTxt.text = Player.current.userName;
        }

        private void UpdatePlayerID()
        {
            idTxt.text = StringUtility.ToString(Player.current.userID);
        }
    }
}
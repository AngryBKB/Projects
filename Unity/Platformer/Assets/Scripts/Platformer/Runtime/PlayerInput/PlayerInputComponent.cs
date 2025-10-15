
using UnityEngine;

namespace Platformer
{
    public class PlayerInputComponent : InputComponent
    {
        public void LoadBindingOverrides()
        {
            if (actionAsset == null)
            {
                return;
            }
            
            var key = string.Format("player_input_map_{0}_rebindings", actionAsset.name);
            LoadBindingOverridesFromJson(PlayerPrefs.GetString(key));
        }

        public void SaveBindingOverrides()
        {
            if (actionAsset == null)
            {
                return;
            }
            
            var json = SaveBindingOverridesAsJson();
            var key = string.Format("player_input_map_{0}_rebindings", actionAsset.name);
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
        }
    }
}

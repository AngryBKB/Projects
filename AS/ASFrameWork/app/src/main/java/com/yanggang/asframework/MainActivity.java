package com.yanggang.asframework;

import android.os.Bundle;
import com.unity3d.player.UnityPlayer;
import com.unity3d.player.UnityPlayerActivity;

public class MainActivity extends UnityPlayerActivity {
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        MessageHelper.getInstance().Init(this);
    }

    public void ReceiveUnityMessage(String msg) {
        MessageHelper.getInstance().ReceiveUnityMessage(msg);
    }

    public void SendASMessage(String msg) {
        UnityPlayer.UnitySendMessage("SDKManager", "ReceiveASMessage", msg);
    }
}

package com.example.unitynative;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;

import org.json.JSONObject;

import java.lang.reflect.Field;

/**
 * Unity C# SDKManager 调用的静态桥接入口。
 */
public final class UnityNativeBridge {
    private static final String TAG = "UnityNativeBridge";

    private UnityNativeBridge() {
    }

    /**
     * 由 SDKManager.SendUnityMessage 调用，JSON 格式：
     * {"type":1,"msg":"...","requestId":1}
     */
    public static void ReceiveUnityMessage(String json) {
        try {
            JSONObject obj = new JSONObject(json);
            int requestId = obj.optInt("requestId", 0);
            String msg = obj.optString("msg", "");

            Activity activity = getUnityActivity();
            if (activity == null) {
                Log.e(TAG, "UnityPlayer.currentActivity is null");
                return;
            }

            Intent intent = new Intent(activity, NativeTestActivity.class);
            intent.putExtra("requestId", requestId);
            intent.putExtra("msg", msg);
            activity.startActivity(intent);
        } catch (Exception e) {
            Log.e(TAG, "ReceiveUnityMessage failed: " + e.getMessage());
        }
    }

    /**
     * 通过反射拿到 UnityPlayer.currentActivity，避免 .androidlib 编译时依赖 unity-classes.jar。
     */
    private static Activity getUnityActivity() throws Exception {
        Class<?> playerClass = Class.forName("com.unity3d.player.UnityPlayer");
        Field field = playerClass.getDeclaredField("currentActivity");
        field.setAccessible(true);
        return (Activity) field.get(null);
    }
}

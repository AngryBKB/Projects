package com.yanggang.asframework;

import android.util.Log;
import org.json.JSONException;
import org.json.JSONObject;

public class MessageHelper {
    private final String TAG = "[MessageHelper]";

    private static MessageHelper instance;
    public static MessageHelper getInstance(){
        if (instance == null){
            instance = new MessageHelper();
        }

        return instance;
    }
    private SDKType[] values;

    private MainActivity activity;

    private MessageHelper(){
        values = SDKType.values();
    }

    public void Init(MainActivity activity){
        this.activity = activity;
    }

    public void ReceiveUnityMessage(String msg) {
        try {
            JSONObject jsonObject = new JSONObject(msg);
            int type = jsonObject.getInt("type");
            DispatchMessage(values[type], jsonObject.getString("msg"));
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    public void SendASMessage(SDKType type, String msg){
        try {
            JSONObject jsonObject = new JSONObject();
            jsonObject.put("type", type.ordinal());
            jsonObject.put("msg", msg);

            activity.SendASMessage(jsonObject.toString());
        } catch (JSONException e) {
            e.printStackTrace();
        }
    }

    private void DispatchMessage(SDKType type, String msg){
        switch (type) {
            case Test:
                Test(msg);
                break;
            default:
                Log.e(TAG, "DispatchMessage: Unexpected value(" + type + ")");
                break;
        }
    }

    private void Test(String msg){
        Log.e(TAG, msg);
        SendASMessage(SDKType.Test, "message from AS!!!!!!!!!!!!!!!!");
    }

    public enum SDKType {
        Test
    }
}

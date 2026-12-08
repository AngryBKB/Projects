package com.example.unitynative;

import android.app.Activity;
import android.graphics.Color;
import android.os.Bundle;
import android.util.Log;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.TextView;

import org.json.JSONObject;

import java.lang.reflect.Method;

/**
 * 原生测试界面：中间标题 + 输入框，右上角关闭按钮。
 * 关闭时把输入内容回传 Unity。
 */
public class NativeTestActivity extends Activity {
    private int requestId;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        requestId = getIntent().getIntExtra("requestId", 0);

        FrameLayout root = new FrameLayout(this);
        root.setBackgroundColor(Color.WHITE);

        LinearLayout center = new LinearLayout(this);
        center.setOrientation(LinearLayout.VERTICAL);
        center.setGravity(Gravity.CENTER);
        center.setLayoutParams(new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MATCH_PARENT,
                ViewGroup.LayoutParams.MATCH_PARENT));

        TextView title = new TextView(this);
        title.setText("测试标题");
        title.setTextSize(24);
        title.setGravity(Gravity.CENTER);
        LinearLayout.LayoutParams titleParams = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.WRAP_CONTENT,
                ViewGroup.LayoutParams.WRAP_CONTENT);
        titleParams.setMargins(0, 0, 0, 48);
        title.setLayoutParams(titleParams);

        final EditText input = new EditText(this);
        input.setHint("请输入内容");
        input.setMinWidth(600);
        input.setGravity(Gravity.CENTER);
        input.setLayoutParams(new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.WRAP_CONTENT,
                ViewGroup.LayoutParams.WRAP_CONTENT));

        center.addView(title);
        center.addView(input);
        root.addView(center);

        Button close = new Button(this);
        close.setText("关闭");
        FrameLayout.LayoutParams closeParams = new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.WRAP_CONTENT,
                ViewGroup.LayoutParams.WRAP_CONTENT,
                Gravity.TOP | Gravity.END);
        closeParams.setMargins(32, 32, 32, 32);
        close.setLayoutParams(closeParams);
        root.addView(close);

        close.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                sendBackToUnity(input.getText().toString());
                finish();
            }
        });

        setContentView(root);
    }

    private void sendBackToUnity(String msg) {
        try {
            JSONObject obj = new JSONObject();
            obj.put("type", 1);
            obj.put("msg", msg);
            obj.put("requestId", requestId);

            Class<?> playerClass = Class.forName("com.unity3d.player.UnityPlayer");
            Method send = playerClass.getMethod("UnitySendMessage", String.class, String.class, String.class);
            send.invoke(null, "SDKManager", "ReceiveASMessage", obj.toString());
        } catch (Exception e) {
            Log.e("NativeTestActivity", "sendBackToUnity failed: " + e.getMessage());
        }
    }
}

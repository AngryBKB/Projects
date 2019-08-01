using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerManager : Manager<TimerManager> {
    private readonly List<TimerInfo> timerInfos = new List<TimerInfo>();
    
    public override void Init(params object[] args) {
        GameManager.Instance.AddCoroutine(Update());
        
#if UNITY_EDITOR
        GameManager.Instance.AddCoroutine(UpdateContent());
#endif
    }

    private TimerManager() {
        
    }

    private IEnumerator Update() {
        while (true) {
            float deltaTime = Time.deltaTime;
            for (int i = timerInfos.Count - 1; i >= 0; i--) {
                var info = timerInfos[i];
                if (!timerInfos[i].Update(deltaTime)) {
                    timerInfos.RemoveAt(i);
                    PoolManager.Instance.ReleaseClass(info);
                }
            }
            
            yield return null;
        }
    }
    
#if UNITY_EDITOR
    private IEnumerator UpdateContent() {
        while (true) {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            stringBuilder.Append("[Timer Manager:TimerInfos] total: " + timerInfos.Count + "\n");
            foreach (var info in timerInfos) {
                stringBuilder.Append(info);
            }

            GameManager.Instance.timerManagerContent = stringBuilder.ToString().TrimEnd('\n');
            yield return null;
        }
    }
#endif

    public void AddTimer(Callback action, float delay) {
        if (action == null) {
            throw new ArgumentNullException();
        }
        
        var info = PoolManager.Instance.GetClass<TimerInfo>(action, delay, 0f, false);
        timerInfos.Add(info);
    }
    
    public void AddTimerRepeating(Callback action, float delay, float rate) {
        if (action == null) {
            throw new ArgumentNullException();
        }

        if (rate < 0.015f) {
            throw new Exception("Timer repeat rate has to be larger than frame rate(1/60 or 1/30)!");
        }
        
        var info = PoolManager.Instance.GetClass<TimerInfo>(action, delay, rate, true);
        timerInfos.Add(info);
    }

    public void RemoveTimer(Callback action) {
        timerInfos.RemoveAll(info => {
            if (info.action == action) {
                PoolManager.Instance.ReleaseClass(info);
                return true;
            }

            return false;
        });
    }

    public override void Dispose() {
        GameManager.Instance.RemoveCoroutine(Update());
#if UNITY_EDITOR
        GameManager.Instance.RemoveCoroutine(UpdateContent());
#endif
        PoolManager.Instance.ReleaseAllClass<TimerInfo>();
        timerInfos.Clear();
    }

    private class TimerInfo : ReusableClass {
        public Callback action { get; private set; }
        
        public float delay { get; private set; }
        
        public float rate { get; private set; }
        
        public bool repeat { get; private set; }

        private float sustainTime;
        private bool actionDelayed;

        private TimerInfo() {
            
        }

        public bool Update(float deltaTime) {
            sustainTime += deltaTime;
            if (!actionDelayed) {
                if (sustainTime > delay) {
                    action();
                    sustainTime = 0;
                    actionDelayed = true;
                    return repeat;
                }
            }
            else {
                if (sustainTime > rate) {
                    action();
                    sustainTime = 0;
                    return repeat;
                }
            }

            return true;
        }

        protected override void OnSpawn(params object[] args) {
            action = (Callback) args[0];
            delay = (float) args[1];
            rate = (float) args[2];
            repeat = (bool) args[3];
            
            sustainTime = 0;
            actionDelayed = false;
        }

        protected override void OnUnspawn() {
            action = null;
            delay = 0;
            rate = 0;
            repeat = false;
            sustainTime = 0;
            actionDelayed = false;
        }

        public override string ToString() {
            return $"name: {action.Method.Name}   delay: {delay}   rate: {rate}   repeat: {repeat}\n";
        }
    }
}
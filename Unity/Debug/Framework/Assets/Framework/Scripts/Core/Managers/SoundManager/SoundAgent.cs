using System;
using UnityEngine;

namespace Framework.Core
{
    public class SoundAgent : MonoBehaviour
    {
        private AudioSource source;
        private Asset asset;

        private Asset clipAsset;
        public Asset ClipAsset
        {
            get { return clipAsset; }
            set
            {
                clipAsset?.Release();

                clipAsset = value;
                source.clip = clipAsset?.audioClip;
                if (source.clip != null && !Pause)
                {
                    Play();
                }
                else
                {
                    Stop();
                }
            }
        }

        public SoundAgent(AudioSource source)
        {
            this.source = source;
        }

        private void Awake()
        {
            source = GetComponent<AudioSource>();
        }

        public bool loop
        {
            get { return source.loop; }
            set { source.loop = value; }
        }

        public bool playOnAwake
        {
            get { return source.playOnAwake; }
            set { source.playOnAwake = value; }
        }

        public bool isPlaying
        {
            get { return source.isPlaying; }
        }

        public int Priority
        {
            get
            {
                return source.priority;
            }
        }

        public bool mute
        {
            get { return source.mute; }
            set { source.mute = value; }
        }

        public float volume
        {
            get { return source.volume; }
            set { source.volume = value; }
        }

        public void Play()
        {
            source.Play();
        }

        public void Stop()
        {
            source.Stop();
        }

        private bool pause;

        public bool Pause
        {
            get { return pause; }
            set
            {
                if (pause == value)
                {
                    return;
                }

                pause = value;
                if (pause)
                {
                    source.Pause();
                }
                else
                {
                    source.UnPause();
                }
            }
        }

        public void PlaySound(SoundConfig config, Asset inAsset)
        {
            asset = inAsset;
            source.volume = config.Volume;
            source.priority = config.Priority;
            source.spatialBlend = config.SpatialBlend;
            source.clip = asset.audioClip;
            source.Play();
        }

        private void Update()
        {
            if (!isPlaying && asset != null)
            {
                source.Stop();
                source.clip = null;
                asset.Release();
                asset = null;
            }
        }
    }
}
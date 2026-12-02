using System;
using System.Collections.Generic;
using UnityEngine;

namespace TownWeKeep
{
    internal sealed class TownAudio : IDisposable
    {
        internal enum Cue { Confirm, Reject, Build, Merchant, Warning, Relief }

        private const int SampleRate = 22050;
        private readonly GameObject root;
        private readonly AudioSource ambience;
        private readonly AudioSource effects;
        private readonly Dictionary<Cue, AudioClip> clips;

        public TownAudio(Transform parent)
        {
            root = new GameObject("River and town audio");
            root.transform.SetParent(parent, false);
            ambience = root.AddComponent<AudioSource>();
            ambience.playOnAwake = false;
            ambience.loop = true;
            ambience.spatialBlend = 0f;
            ambience.clip = MakeRiver();

            effects = root.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            effects.spatialBlend = 0f;
            clips = new Dictionary<Cue, AudioClip>
            {
                { Cue.Confirm, MakeTone("Confirm", 0.14f, 530f, 720f, 0.05f) },
                { Cue.Reject, MakeTone("Unavailable", 0.18f, 210f, 160f, 0.04f) },
                { Cue.Build, MakeTone("Timber", 0.22f, 145f, 92f, 0.45f) },
                { Cue.Merchant, MakeTone("Merchant", 0.92f, 392f, 588f, 0.015f) },
                { Cue.Warning, MakeTone("Warning", 1.15f, 164f, 133f, 0.025f) },
                { Cue.Relief, MakeTone("Relief", 1.24f, 330f, 490f, 0.015f) },
            };
            ambience.Play();
        }

        public void SetVolume(float volume)
        {
            ambience.volume = volume * 0.38f;
            effects.volume = volume * 0.68f;
        }

        public void Play(Cue cue) => effects.PlayOneShot(clips[cue]);

        public void Dispose()
        {
            ambience.Stop();
            UnityEngine.Object.Destroy(ambience.clip);
            foreach (AudioClip clip in clips.Values)
                UnityEngine.Object.Destroy(clip);
            UnityEngine.Object.Destroy(root);
        }

        private static AudioClip MakeRiver()
        {
            const float length = 8f;
            float[] samples = new float[(int)(SampleRate * length)];
            var random = new System.Random(214);
            float screened = 0f;
            float low = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / SampleRate;
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                screened += (noise - screened) * 0.32f;
                low += (screened - low) * 0.014f;
                float swell = 0.74f + 0.15f * Mathf.Sin(t * 3.93f) + 0.09f * Mathf.Sin(t * 8.64f);
                float edge = Mathf.SmoothStep(0f, 1f, Mathf.Min(t, length - t) / 0.12f);
                samples[i] = (screened * 0.29f * swell + low * 0.35f) * edge;
            }

            return MakeClip("Riverbank", samples);
        }

        private static AudioClip MakeTone(string name, float duration, float start, float end, float roughness)
        {
            float[] samples = new float[(int)(SampleRate * duration)];
            var random = new System.Random(63);
            float phase = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / SampleRate;
                float progress = t / duration;
                phase += Mathf.Lerp(start, end, progress) * (2f * Mathf.PI / SampleRate);
                float envelope = Mathf.Min(1f, t * 170f) * (1f - progress) * Mathf.Exp(-4f * progress);
                float carrier = Mathf.Sin(phase) * 0.7f + Mathf.Sin(phase * 2.014f) * 0.2f;
                float noise = (float)(random.NextDouble() * 2.0 - 1.0);
                samples[i] = (carrier * (1f - roughness) + noise * roughness) * 0.49f * envelope;
            }

            return MakeClip(name, samples);
        }

        private static AudioClip MakeClip(string name, float[] samples)
        {
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}

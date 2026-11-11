using System;
using UnityEngine;

// Simple stand-in sound effects, generated in code so the game has sound before the real audio exists.
// To replace one, drop your own clip into the matching slot on LevelRules (or Walk Sound on the Enemy).
// Nothing in here needs to be edited.
public static class PlaceholderAudio
{
    const int Rate = 22050;   // samples per second

    static AudioClip step, pickup, lifeLost, shield, monkey, shoo, win, lose, laughLoop;

    public static AudioClip Step { get { if (step == null) step = BuildStep(); return step; } }
    public static AudioClip Pickup { get { if (pickup == null) pickup = BuildPickup(); return pickup; } }
    public static AudioClip LifeLost { get { if (lifeLost == null) lifeLost = BuildLifeLost(); return lifeLost; } }
    public static AudioClip Shield { get { if (shield == null) shield = BuildShield(); return shield; } }
    public static AudioClip Monkey { get { if (monkey == null) monkey = BuildMonkey(); return monkey; } }
    public static AudioClip Shoo { get { if (shoo == null) shoo = BuildShoo(); return shoo; } }
    public static AudioClip Win { get { if (win == null) win = BuildWin(); return win; } }
    public static AudioClip Lose { get { if (lose == null) lose = BuildLose(); return lose; } }
    public static AudioClip LaughLoop { get { if (laughLoop == null) laughLoop = BuildLaughLoop(); return laughLoop; } }

    // --- The sounds ---

    // A soft footstep thud
    static AudioClip BuildStep()
    {
        float[] b = Buffer(0.1f);
        AddTone(b, 0f, 0.09f, 110f, 55f, 0.9f, false);
        AddNoise(b, 0f, 0.03f, 0.25f, 1);
        return Make("Placeholder Step", b);
    }

    // Two quick rising blips
    static AudioClip BuildPickup()
    {
        float[] b = Buffer(0.24f);
        AddTone(b, 0f, 0.09f, 880f, 880f, 0.5f, false);
        AddTone(b, 0.08f, 0.15f, 1320f, 1320f, 0.5f, false);
        return Make("Placeholder Pickup", b);
    }

    // A falling buzz
    static AudioClip BuildLifeLost()
    {
        float[] b = Buffer(0.46f);
        AddTone(b, 0f, 0.45f, 320f, 110f, 0.4f, true);
        return Make("Placeholder Life Lost", b);
    }

    // A "shh"
    static AudioClip BuildShield()
    {
        float[] b = Buffer(0.4f);
        AddNoise(b, 0f, 0.38f, 0.5f, 2);
        AddTone(b, 0f, 0.2f, 600f, 900f, 0.15f, false);
        return Make("Placeholder Shield", b);
    }

    // A few rising chirps
    static AudioClip BuildMonkey()
    {
        float[] b = Buffer(0.5f);
        for (int i = 0; i < 4; i++)
            AddTone(b, i * 0.11f, 0.09f, 900f + i * 120f, 1500f + i * 100f, 0.45f, false);
        return Make("Placeholder Monkey", b);
    }

    // One falling squeak
    static AudioClip BuildShoo()
    {
        float[] b = Buffer(0.22f);
        AddTone(b, 0f, 0.2f, 1400f, 500f, 0.45f, false);
        return Make("Placeholder Shoo", b);
    }

    // A short rising fanfare
    static AudioClip BuildWin()
    {
        float[] notes = { 523f, 659f, 784f, 1047f };
        float[] b = Buffer(0.85f);
        for (int i = 0; i < notes.Length; i++)
            AddTone(b, i * 0.12f, i == notes.Length - 1 ? 0.45f : 0.16f, notes[i], notes[i], 0.45f, false);
        return Make("Placeholder Win", b);
    }

    // Three falling notes
    static AudioClip BuildLose()
    {
        float[] notes = { 392f, 330f, 262f };
        float[] b = Buffer(0.8f);
        for (int i = 0; i < notes.Length; i++)
            AddTone(b, i * 0.2f, i == notes.Length - 1 ? 0.38f : 0.22f, notes[i], notes[i] * 0.97f, 0.45f, false);
        return Make("Placeholder Lose", b);
    }

    // "Ha ha ha ha", with silence at both ends so it loops cleanly
    static AudioClip BuildLaughLoop()
    {
        float[] b = Buffer(1f);
        for (int i = 0; i < 4; i++)
        {
            float start = 0.04f + i * 0.22f;
            float pitch = 300f - i * 14f;
            AddTone(b, start, 0.13f, pitch, pitch * 0.78f, 0.5f, false);
            AddTone(b, start, 0.13f, pitch * 2f, pitch * 1.56f, 0.2f, false);
            AddNoise(b, start, 0.04f, 0.12f, 3 + i);
        }
        return Make("Placeholder Laugh", b);
    }

    // --- Helpers ---

    static float[] Buffer(float seconds)
    {
        return new float[Mathf.Max(1, Mathf.RoundToInt(seconds * Rate))];
    }

    static AudioClip Make(string name, float[] samples)
    {
        for (int i = 0; i < samples.Length; i++) samples[i] = Mathf.Clamp(samples[i], -1f, 1f);

        AudioClip clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // Adds a note that glides from one pitch to another, with a quick start and a fading tail
    static void AddTone(float[] buffer, float start, float length, float fromHz, float toHz, float volume, bool square)
    {
        int first = Mathf.RoundToInt(start * Rate);
        int count = Mathf.Max(1, Mathf.RoundToInt(length * Rate));
        double phase = 0.0;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            phase += 2.0 * Math.PI * Mathf.Lerp(fromHz, toHz, t) / Rate;

            int index = first + i;
            if (index < 0 || index >= buffer.Length) continue;

            float wave = (float)Math.Sin(phase);
            if (square) wave = wave >= 0f ? 1f : -1f;

            float envelope = Mathf.Min(1f, t * 20f) * (1f - t);
            buffer[index] += wave * envelope * volume;
        }
    }

    // Adds a burst of hiss that fades out
    static void AddNoise(float[] buffer, float start, float length, float volume, int seed)
    {
        int first = Mathf.RoundToInt(start * Rate);
        int count = Mathf.Max(1, Mathf.RoundToInt(length * Rate));
        System.Random random = new System.Random(seed);   // always the same, so the sound never changes

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float sample = (float)(random.NextDouble() * 2.0 - 1.0);

            int index = first + i;
            if (index < 0 || index >= buffer.Length) continue;

            float fadeIn = Mathf.Min(1f, i / (0.003f * Rate));   // avoids a click at the start
            buffer[index] += sample * fadeIn * (1f - t) * (1f - t) * volume;
        }
    }
}

using System.Collections.Generic;
using Random = System.Random;
using System.Collections;
using System.Reflection;
using UnityEngine;
using System;
using Utils;
using UnityEngine.Audio;

namespace Managers
{
    /// <summary>
    /// The class that plays the songs and loads them
    /// </summary>
    public class MusicManager : MonoBehaviour
    {
        public static MusicManager instance { private set; get; }

        [Header("Settings")]
        [SerializeField] private int minDelay;
        [SerializeField] private int maxDelay;
        [SerializeField] private int fadeInTime;
        [SerializeField] bool skipSong;

        [Header("Attributes")]
        [SerializeField] private AudioSource musicAudioSource;
        [SerializeField] private AudioMixer mixer;

        // Private attributes
        private AudioClip[] songs;
        private int lastSongIndex;
        private Random random;

        /// <summary>
        /// True if we are playing one song after the other, NOT if music is playing
        /// Use IsMusicPlaying() for that
        /// </summary>
        private bool playing;
        
        

        private void Awake()
        {
            if (!instance) instance = this;
            lastSongIndex = -1;
            songs = InitMusic();
            random = new Random();
            StartPlaying(random.Next(minDelay,maxDelay));
        }

        private void Update()
        {
            if (musicAudioSource.time < fadeInTime && fadeInTime > 0) //Fade in
            {
                musicAudioSource.volume = MathPD.EaseInCubed(0.25f, 1, Math.Min(musicAudioSource.time/fadeInTime, 1));
            }
            else musicAudioSource.volume = 1;
            
            
            if (playing && !musicAudioSource.isPlaying) //Happens when the current song ended
                StartPlaying(random.Next(minDelay,maxDelay));
            else if (skipSong)
            {
                skipSong = false;
                StartPlaying(random.Next(minDelay,maxDelay));
            }
        }

        /// <summary>
        /// Checks for all songs in the "Assets/Audio/Music" folder and returns them
        /// </summary>
        private AudioClip[] InitMusic()
        {
            if (songs != null) return songs;

            List<AudioClip> songsList = new List<AudioClip>();
            songsList.AddRange(Resources.LoadAll<AudioClip>("Audio/Music"));
            
            return songsList.ToArray();
        }

        /// <summary>
        /// Starts playing one of the loaded songs at random
        /// </summary>
        /// <param name="loop">If the song loop when it is done</param>
        /// <param name="delay">After how much time should it play</param>
        /// <param name="once">If other songs should play after this song ends</param>
        private void StartPlaying(int delay = 0, bool loop = false, bool once = false)
        {
            int nextSongIndex = lastSongIndex;
            while (nextSongIndex == lastSongIndex)
            {   //Even though getting a song twice **is** random, it doesn't **feel** random
                //We could go with a history and remove the last 2-3 songs, but we have 3 songs
                nextSongIndex = random.Next(0, songs.Length);
            }

            lastSongIndex = nextSongIndex;
            StartPlaying(songs[nextSongIndex],delay,loop, once);
        }

        /// <summary>
        /// Starts playing the selected song
        /// </summary>
        /// <param name="song">The song to be played</param>
        /// <param name="delay">After how much time should it play</param>
        /// <param name="loop">If the song loop when it is done</param>
        /// <param name="once">If other songs should play after this song ends</param>
        private void StartPlaying(AudioClip song, int delay = 0, bool loop = false, bool once = false)
        {
            musicAudioSource.loop = loop;
            musicAudioSource.clip = song;
            musicAudioSource.PlayDelayed(delay);
            playing = !(once || loop);
        }

        /// <summary>
        /// Immediately stops playing music
        /// </summary>
        public void StopPlaying()
        {
            musicAudioSource.Stop();
            musicAudioSource.clip = null;
            musicAudioSource.loop = false;
            playing = false;
        }

        /// <summary>
        /// True if ANY music is playing, including one-shot songs
        /// </summary>
        public bool IsMusicPlaying() => musicAudioSource.isPlaying;
        

        /// <summary>
        /// Plays an audio clip at a certain position
        /// by creating an empty game object and destroying it once the sound ends
        /// </summary>
        /// <param name="position">Where we want the sound to be emitted</param>
        /// <param name="sound">The sound to be played</param>
        /// <param name="pitch">The pitch at which the clip will be played (if set to minValue, will randomise)</param>
        /// <param name="volume">The volume at which the clip will be played</param>
        /// <param name="sourceSettings">An optional source that contains all the specific parameters you want</param>
        public void PlaySoundAt(Vector3 position, AudioClip sound, float pitch = 1, float volume = 1, AudioSource sourceSettings = null)
        {
            if (!sound) 
                return;
            
            GameObject sourceHolder = new GameObject();
            sourceHolder.transform.SetParent(transform);
            sourceHolder.transform.position = position;

            AudioSource source = sourceHolder.AddComponent<AudioSource>();
            source.outputAudioMixerGroup = mixer.FindMatchingGroups("Game")[0];

            source.maxDistance = 20;
            if (sourceSettings)
            {
                FieldInfo[] fields = sourceSettings.GetType().GetFields();
                foreach (FieldInfo field in fields) field.SetValue(source, field.GetValue(sourceSettings));
            }
            
            source.pitch = pitch;
            source.volume = volume;
            source.clip = sound;
            source.Play();
            
            StartCoroutine(RemoveSoundAfterTime(sourceHolder,sound.length));
        }

        private IEnumerator RemoveSoundAfterTime(GameObject sourceHolder, float time)
        {
            yield return new WaitForSeconds(time);
            Destroy(sourceHolder);
        }
        
    }
}
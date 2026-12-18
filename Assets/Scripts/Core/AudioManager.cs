using UnityEngine;

// Efectes de so. Cada un té el seu fitxer a Assets/Resources/Audio/SFX.
public enum Sfx
{
    UiHover, UiClick, UiPause,
    LaserShot, LaserShotStrong, TargetHit, BombLaunch, BombExplosion,
    EnemyShot, EnemyExplosion,
    PlayerHit, ShieldLow, PlayerExplosion, BarrelRoll, ShotDeflect,
    PickupShield, PickupLaser, PickupBomb, Checkpoint,
    BossWeakPointAppear, BossWeakPointDestroyed, BossMaceRaise, BossMaceSwing, BossExplosion
}

// Volums del panell de Settings.
public enum VolumeType { Master, Music, Effects }

// Músiques, a Assets/Resources/Audio/Music.
public enum Music { None, Menu, Level, Boss, Victory, GameOver }

// Fa sonar els efectes i la música. El crea el GameManager en començar.
// Els sons es carreguen de Resources el primer cop que es fan servir.
// Ús: AudioManager.Play(Sfx.LaserShot) o AudioManager.PlayMusic(Music.Boss).
public class AudioManager : MonoBehaviour
{
    class SoundInfo
    {
        public Sfx sound;
        public string file;
        public float volume;
        public float cooldown;        // segons mínims entre dos cops el mateix so
        public float pitchVariation;  // canvi de to a l'atzar

        public SoundInfo(Sfx sound, string file, float volume, float cooldown, float pitchVariation)
        {
            this.sound = sound;
            this.file = file;
            this.volume = volume;
            this.cooldown = cooldown;
            this.pitchVariation = pitchVariation;
        }
    }

    // El cooldown evita que molts sons iguals alhora es solapin.
    static readonly SoundInfo[] sounds =
    {
        //            so                           fitxer                       volum  cooldown  to
        new SoundInfo(Sfx.UiHover,                "ui_hover",                  0.5f,  0.05f,    0f),
        new SoundInfo(Sfx.UiClick,                "ui_click",                  0.7f,  0.05f,    0f),
        new SoundInfo(Sfx.UiPause,                "ui_pause",                  0.7f,  0.1f,     0f),
        new SoundInfo(Sfx.LaserShot,              "laser_shot",                0.35f, 0.05f,    0.08f),
        new SoundInfo(Sfx.LaserShotStrong,        "laser_shot_strong",         0.4f,  0.05f,    0.08f),
        new SoundInfo(Sfx.TargetHit,              "target_hit",                0.5f,  0.05f,    0.1f),
        new SoundInfo(Sfx.BombLaunch,             "bomb_launch",               0.7f,  0.1f,     0.05f),
        new SoundInfo(Sfx.BombExplosion,          "bomb_explosion",            0.9f,  0.1f,     0.05f),
        new SoundInfo(Sfx.EnemyShot,              "enemy_shot",                0.35f, 0.06f,    0.1f),
        new SoundInfo(Sfx.EnemyExplosion,         "enemy_explosion",           0.7f,  0.08f,    0.1f),
        new SoundInfo(Sfx.PlayerHit,              "player_hit",                0.8f,  0.1f,     0.05f),
        new SoundInfo(Sfx.ShieldLow,              "shield_low",                0.7f,  1f,       0f),
        new SoundInfo(Sfx.PlayerExplosion,        "player_explosion",          1f,    0.5f,     0f),
        new SoundInfo(Sfx.BarrelRoll,             "barrel_roll",               0.7f,  0.2f,     0.05f),
        new SoundInfo(Sfx.ShotDeflect,            "shot_deflect",              0.6f,  0.05f,    0.1f),
        new SoundInfo(Sfx.PickupShield,           "pickup_shield",             0.8f,  0.1f,     0f),
        new SoundInfo(Sfx.PickupLaser,            "pickup_laser",              0.8f,  0.1f,     0f),
        new SoundInfo(Sfx.PickupBomb,             "pickup_bomb",               0.8f,  0.1f,     0f),
        new SoundInfo(Sfx.Checkpoint,             "checkpoint",                0.8f,  0.5f,     0f),
        new SoundInfo(Sfx.BossWeakPointAppear,    "boss_weakpoint_appear",     0.8f,  0.3f,     0f),
        new SoundInfo(Sfx.BossWeakPointDestroyed, "boss_weakpoint_destroyed",  1f,    0.2f,     0f),
        new SoundInfo(Sfx.BossMaceRaise,          "boss_mace_raise",           0.8f,  0.2f,     0.05f),
        new SoundInfo(Sfx.BossMaceSwing,          "boss_mace_swing",           0.9f,  0.2f,     0.05f),
        new SoundInfo(Sfx.BossExplosion,          "boss_explosion",            1f,    1f,       0f),
    };

    // En el mateix ordre que l'enum Music.
    static readonly string[] musicFiles = { "", "music_menu", "music_level", "music_boss", "music_victory", "music_game_over" };

    const string sfxFolder = "Audio/SFX/";
    const string musicFolder = "Audio/Music/";
    const int voices = 16;               // efectes que poden sonar alhora

    [Header("Volum")]
    [Range(0f, 1f)] public float masterVolume = SettingsPanel.DefaultMasterVolume;
    [Range(0f, 1f)] public float musicVolume = SettingsPanel.DefaultMusicVolume;
    [Range(0f, 1f)] public float sfxVolume = SettingsPanel.DefaultEffectsVolume;
    public float pausedMusicVolume = 0.35f;   // volum de la música en pausa
    public float musicFadeTime = 1f;

    static AudioManager instance;

    SoundInfo[] infoBySound;
    AudioClip[] sfxClips;
    bool[] sfxLoaded;                    // per no tornar a buscar un fitxer que no hi és
    float[] lastPlayed;

    AudioSource[] sfxSources;
    int nextSource = 0;

    // Dues fonts per a la música, perquè una baixi mentre l'altra puja.
    AudioSource[] musicSources = new AudioSource[2];
    int currentMusicSource = 0;
    Music currentMusic = Music.None;
    float[] musicFades = new float[2];   // 0 silenci, 1 volum normal
    bool paused = false;

    // Es torna a crear a cada recàrrega de l'escena.
    public static AudioManager Create()
    {
        if (instance != null)
            return instance;

        GameObject obj = new GameObject("AudioManager");
        instance = obj.AddComponent<AudioManager>();
        return instance;
    }

    void Awake()
    {
        // Volums guardats amb PlayerPrefs. Si no n'hi ha, queden els inicials.
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", masterVolume);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", musicVolume);
        sfxVolume = PlayerPrefs.GetFloat("EffectsVolume", sfxVolume);

        int count = System.Enum.GetValues(typeof(Sfx)).Length;
        infoBySound = new SoundInfo[count];
        for (int i = 0; i < sounds.Length; i++)
            infoBySound[(int)sounds[i].sound] = sounds[i];

        sfxClips = new AudioClip[count];
        sfxLoaded = new bool[count];
        lastPlayed = new float[count];
        for (int i = 0; i < count; i++)
            lastPlayed[i] = -100f;

        sfxSources = new AudioSource[voices];
        for (int i = 0; i < voices; i++)
            sfxSources[i] = CreateSource();

        for (int i = 0; i < musicSources.Length; i++)
            musicSources[i] = CreateSource();
    }

    AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // so 2D
        return source;
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    // ---------- Efectes ----------

    public static void Play(Sfx sound)
    {
        if (instance != null)
            instance.PlaySfx(sound);
    }

    void PlaySfx(Sfx sound)
    {
        int index = (int)sound;
        SoundInfo info = infoBySound[index];

        // Temps sense escalar perquè també soni en pausa.
        if (Time.unscaledTime < lastPlayed[index] + info.cooldown)
            return;

        AudioClip clip = GetClip(index);
        if (clip == null)
            return;

        lastPlayed[index] = Time.unscaledTime;

        // Cada efecte en una font diferent, perquè el canvi de to no afecti els altres.
        AudioSource source = sfxSources[nextSource];
        nextSource = (nextSource + 1) % sfxSources.Length;

        source.clip = clip;
        source.volume = info.volume * sfxVolume * masterVolume;
        source.pitch = 1f + Random.Range(-info.pitchVariation, info.pitchVariation);
        source.loop = false;
        source.Play();
    }

    AudioClip GetClip(int index)
    {
        if (!sfxLoaded[index])
        {
            sfxLoaded[index] = true;
            string path = sfxFolder + infoBySound[index].file;
            sfxClips[index] = Resources.Load<AudioClip>(path);
            if (sfxClips[index] == null)
                Debug.LogWarning("Falta el so " + path + " (a Assets/Resources)");
        }
        return sfxClips[index];
    }

    // ---------- Volum ----------

    public static float GetVolume(VolumeType type)
    {
        if (instance == null)
            return 0f;

        switch (type)
        {
            case VolumeType.Master: return instance.masterVolume;
            case VolumeType.Music: return instance.musicVolume;
            default: return instance.sfxVolume;
        }
    }

    // La crida el panell de Settings.
    public static void SetVolume(VolumeType type, float volume)
    {
        if (instance == null)
            return;

        // Arrodonim a dècimes per evitar valors com 0,30000001.
        volume = Mathf.Clamp01(Mathf.Round(volume * 10f) / 10f);

        switch (type)
        {
            case VolumeType.Master:
                instance.masterVolume = volume;
                PlayerPrefs.SetFloat("MasterVolume", volume);
                break;
            case VolumeType.Music:
                instance.musicVolume = volume;
                PlayerPrefs.SetFloat("MusicVolume", volume);
                break;
            default:
                instance.sfxVolume = volume;
                PlayerPrefs.SetFloat("EffectsVolume", volume);
                break;
        }
        PlayerPrefs.Save();
    }

    // ---------- Música ----------

    public static void PlayMusic(Music music)
    {
        if (instance != null)
            instance.ChangeMusic(music);
    }

    public static void StopMusic()
    {
        if (instance != null)
            instance.ChangeMusic(Music.None);
    }

    // En pausa la música baixa però no s'atura.
    public static void SetPaused(bool value)
    {
        if (instance != null)
            instance.paused = value;
    }

    void ChangeMusic(Music music)
    {
        if (music == currentMusic)
            return;

        currentMusic = music;
        if (music == Music.None)
            return;

        string path = musicFolder + musicFiles[(int)music];
        AudioClip clip = Resources.Load<AudioClip>(path);
        if (clip == null)
        {
            Debug.LogWarning("Falta la música " + path + " (a Assets/Resources)");
            currentMusic = Music.None;
            return;
        }

        // La nova va a l'altra font i comença en silenci.
        currentMusicSource = 1 - currentMusicSource;
        AudioSource source = musicSources[currentMusicSource];
        source.clip = clip;
        source.loop = music != Music.Victory && music != Music.GameOver;
        musicFades[currentMusicSource] = 0f;
        source.volume = 0f;
        source.Play();
    }

    void Update()
    {
        // Temps sense escalar perquè també funcioni en pausa.
        float step = Time.unscaledDeltaTime / musicFadeTime;

        float volume = musicVolume * masterVolume;
        if (paused)
            volume *= pausedMusicVolume;

        for (int i = 0; i < musicSources.Length; i++)
        {
            AudioSource source = musicSources[i];
            if (!source.isPlaying)
                continue;

            bool current = i == currentMusicSource && currentMusic != Music.None;
            musicFades[i] = Mathf.MoveTowards(musicFades[i], current ? 1f : 0f, step);
            source.volume = volume * musicFades[i];

            if (!current && musicFades[i] <= 0f)
                source.Stop();
        }
    }
}

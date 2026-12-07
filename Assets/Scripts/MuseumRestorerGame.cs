using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public partial class MuseumRestorerGame : MonoBehaviour
{
    private Canvas canvas;
        private Font font;
        private GameObject root;
        private Text statusText;
        private Text infoText;
        private Text messageText;
        private Text timerText;
        private float remainingTime;
        private Slider volumeSlider;
        private InputField characterNameInput;
        private int characterColorIndex = 0;
        private int characterGenderIndex = 0;
        private string characterName = "";
        private readonly Color[] characterColors = { new Color(1f, .78f, .12f), new Color(1f, .43f, .12f), new Color(.18f, .55f, .95f) };

        private int screen = 0; 
        private int level = 1;
        private int collected = 0;
        private int mistakes = 0;
        private int target = 5;
        private int copies = 2;
        private int unlocked = 1;
        private int bestScore = 0;
        private int runScore = 0;
        private bool gachaFreeSpin = false;
        private bool gachaFinalMode = false;
        private string lastGachaMessage = "";
        private int lastGachaPoints = 0;
        private bool isPaused = false;
        private bool focusPause = false;
        private float volume = 0.8f;
        private AudioSource musicAudioSource;
        private AudioSource effectsAudioSource;

        private class FireworkParticle
        {
            public RectTransform rect;
            public Vector2 velocity;
            public float life;
            public float maxLife;
            public Image image;
        }
        private readonly List<FireworkParticle> fireworks = new List<FireworkParticle>();
        private float nextFireworkTime = 0f;

        private readonly List<Button> tileButtons = new List<Button>();
        private readonly List<int> tileTypes = new List<int>(); 
        private PlayerController playerController;
        private BoardController boardController;
        private Text playerText;
        private Text[] tileLabels;
        private Image[] tileIcons;

        private Color bg = VisualTheme.Background;
        private Color panel = VisualTheme.Panel;
        private Color gold = VisualTheme.Gold;
        private Color mint = VisualTheme.Authentic;
        private Color red = VisualTheme.Fake;

    private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            unlocked = 1;
            SaveService.SetUnlockedLevel(1);
            volume = SaveService.GetVolume();
            AudioListener.volume = volume;
            InitializeAudio();
            characterColorIndex = SaveService.GetCharacterColor();
            characterGenderIndex = SaveService.GetCharacterGender();
            boardController = gameObject.GetComponent<BoardController>();
            if (boardController == null)
                boardController = gameObject.AddComponent<BoardController>();

            GameObject playerObject = new GameObject("Player");
            playerObject.transform.SetParent(transform, false);
            playerController = playerObject.AddComponent<PlayerController>();

            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            CreateCanvas();
            if (SaveService.HasSeenTutorial())
                ShowMenu();
            else
                ShowTutorial(false);
        }

    private void Update()
    {
        KeepBackgroundMusicPlaying();
        if (screen == 6)
        {
            UpdateFireworks();
            return;
        }
        if (screen != 2 || isPaused) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerText();
            Lose(true);
            return;
        }
        UpdateTimerText();

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            MovePlayer(-1);
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            MovePlayer(1);
        else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            MovePlayer(-8);
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            MovePlayer(8);

        if (Input.GetKeyDown(KeyCode.Escape)) ShowPause(false);
    }

    private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && screen == 2 && !isPaused)
            {
                focusPause = true;
                ShowPause(true);
            }
        }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ByteDance.PICO.SpatialAdapter;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

namespace AnswerBook
{
    public enum BookState { Closed, Opening, Open, Flipping }

    public class AnswerBookGame : MonoBehaviour
    {
        public Transform bookRoot;
        public Transform coverPivot;
        public Transform flipPivot;
        public Transform openGroup;
        public Transform closedExtras;
        public Transform rightPage;
        public Transform leftPage;
        public Transform auraRing;
        public Transform backRing;
        public Transform orbRoot;
        public Transform hintQuad;
        public Transform[] orbs;
        public Light keyLight;
        public Light rimLight;
        public Light fillLight;
        public ParticleSystem ambientParticles;
        public ParticleSystem burstParticles;
        public Transform witchRoot;
        public Transform witchAura;
        public Transform witchBody;
        public Transform witchOrbGlow;
        public Transform witchOrb;
        public Transform spellBeam;
        public Transform shockwave;

        private const int AnswerCount = 100;
        private const float CoverClosedX = -0.1875f;
        private const float CoverOpenX = 0.0f;

        private Renderer _rightPageRenderer;
        private Renderer _flipRenderer;
        private Renderer _hintRenderer;
        private Renderer _auraRenderer;
        private Material _rightPageMat;
        private Material _flipMat;
        private Material _hintMat;
        private Material _auraMat;
        private Texture2D _hintIdle;
        private Texture2D _hintOpen;
        private Texture2D _currentPageTex;
        private AudioSource _audio;
        private AudioClip _clipOpen;
        private AudioClip _clipFlip;
        private AudioClip _clipReveal;
        private AudioClip _clipUi;

        private Material _orbGlowMat;
        private Material _beamMat;
        private Material _shockMat;
        private Vector3 _witchRootBasePos;
        private Vector3 _witchAuraBaseScale = new Vector3(0.72f, 1.04f, 1f);
        private Vector3 _orbGlowBaseScale = new Vector3(0.18f, 0.18f, 1f);
        private Vector3 _beamBaseScale = new Vector3(0.34f, 0.065f, 1f);
        private Vector3 _shockBaseScale = new Vector3(0.7f, 0.7f, 1f);
        private float _cast;
        private Texture2D _flipTex;
        private const int PageCacheSize = 6;
        private readonly Dictionary<int, Texture2D> _pageCache = new Dictionary<int, Texture2D>();
        private readonly Queue<int> _pageOrder = new Queue<int>();

        private BookState _state = BookState.Closed;
        private float _stateTime;
        private float _clock;
        private int _currentId = -1;
        private int _nextId = -1;
        private int _count;
        private int _lastSavedId = -1;
        private string _history = "";
        private bool _revealed;
        private bool _flipSwapped;
        private float _pulse;
        private float _coverT;
        private float _flipT;
        private float _rightScale;
        private float _openScale;
        private float _closedScale;
        private float _lastTap = -10f;
        private float _keyBase = 0.55f;
        private float _rimBase = 0.42f;
        private float _fillBase = 0.35f;
        private Vector3 _rightBaseScale = new Vector3(0.375f, 0.5f, 1f);
        private Vector3 _auraBaseScale = new Vector3(0.78f, 0.78f, 1f);
        private Vector3 _backBaseScale = new Vector3(0.84f, 0.84f, 1f);
        private float _perfTimer;
        private int _perfFrames;
        private float _perfStart;
        private float _baseY;
        private Vector3 _orbBasePositionsOffset;
        private bool _autoDemo;
        private int _demoIndex;
        private float[] _demoTimes = new float[] { 2.0f, 4.6f, 8.2f, 11.8f, 15.4f };
        private System.Random _rng;
        private bool _inputReady;

        private void Awake()
        {
            _rng = new System.Random(unchecked(Environment.TickCount * 397 ^ 0x5f3759df));
            CacheRefs();
            InitSceneState();
            InitAudio();
            InitInput();
            LoadSave();
            PreloadNext();
            DetectAutoDemo();
            Debug.Log("AB_BOOT unity=" + Application.unityVersion + " gfx=" + SystemInfo.graphicsDeviceType + " autoDemo=" + _autoDemo);
        }

        private void CacheRefs()
        {
            if (bookRoot == null) bookRoot = transform.Find("BookRoot");
            if (coverPivot == null && bookRoot != null) coverPivot = bookRoot.Find("CoverPivot");
            if (flipPivot == null && bookRoot != null) flipPivot = bookRoot.Find("FlipPivot");
            if (openGroup == null && bookRoot != null) openGroup = bookRoot.Find("OpenGroup");
            if (closedExtras == null && bookRoot != null) closedExtras = bookRoot.Find("ClosedExtras");
            if (rightPage == null && openGroup != null) rightPage = openGroup.Find("RightPage");
            if (leftPage == null && openGroup != null) leftPage = openGroup.Find("LeftPage");
            if (auraRing == null && bookRoot != null) auraRing = bookRoot.Find("AuraRing");
            if (backRing == null && bookRoot != null) backRing = bookRoot.Find("BackRing");
            if (orbRoot == null && bookRoot != null) orbRoot = bookRoot.Find("OrbRoot");
            if (hintQuad == null) hintQuad = transform.Find("HintQuad");
            if (rightPage != null) _rightPageRenderer = rightPage.GetComponent<Renderer>();
            if (flipPivot != null) _flipRenderer = flipPivot.GetComponentInChildren<Renderer>(true);
            if (hintQuad != null) _hintRenderer = hintQuad.GetComponent<Renderer>();
            if (auraRing != null) _auraRenderer = auraRing.GetComponent<Renderer>();
            if (keyLight == null) keyLight = FindLight("KeyLight");
            if (rimLight == null) rimLight = FindLight("RimLight");
            if (fillLight == null) fillLight = FindLight("FillLight");
            if (ambientParticles == null) ambientParticles = FindParticle("AmbientParticles");
            if (burstParticles == null) burstParticles = FindParticle("BurstParticles");
            if (witchRoot == null) witchRoot = transform.Find("WitchRoot");
            if (witchAura == null && witchRoot != null) witchAura = witchRoot.Find("WitchAura");
            if (witchBody == null && witchRoot != null) witchBody = witchRoot.Find("WitchBody");
            if (witchOrbGlow == null && witchRoot != null) witchOrbGlow = witchRoot.Find("WitchOrbGlow");
            if (witchOrb == null && witchRoot != null) witchOrb = witchRoot.Find("WitchOrb");
            if (spellBeam == null) spellBeam = transform.Find("SpellBeam");
            if (shockwave == null) shockwave = transform.Find("Shockwave");
        }

        private Light FindLight(string n)
        {
            var t = transform.Find(n);
            return t != null ? t.GetComponent<Light>() : null;
        }

        private ParticleSystem FindParticle(string n)
        {
            var t = transform.Find(n);
            return t != null ? t.GetComponent<ParticleSystem>() : null;
        }

        private void InitSceneState()
        {
            _baseY = bookRoot != null ? bookRoot.localPosition.y : 0f;
            if (_rightPageRenderer != null) _rightPageMat = _rightPageRenderer.material;
            if (_flipRenderer != null) _flipMat = _flipRenderer.material;
            if (_hintRenderer != null) _hintMat = _hintRenderer.material;
            if (_auraRenderer != null) _auraMat = _auraRenderer.material;
            _hintIdle = Resources.Load<Texture2D>("AnswerBook/hint_idle");
            _hintOpen = Resources.Load<Texture2D>("AnswerBook/hint_open");
            if (_hintMat != null && _hintIdle != null) _hintMat.SetTexture("_BaseMap", _hintIdle);
            if (coverPivot != null) { coverPivot.localRotation = Quaternion.identity; coverPivot.localPosition = Vector3.zero; }
            _coverT = 0f; _flipT = 0f; _rightScale = 0f; _openScale = 0f; _closedScale = 1f;
            ApplyVisibility();
            if (bookRoot != null)
            {
                var p = bookRoot.localPosition; p.x = CoverClosedX; bookRoot.localPosition = p;
            }
            if (keyLight != null) _keyBase = keyLight.intensity;
            if (rimLight != null) _rimBase = rimLight.intensity;
            if (fillLight != null) _fillBase = fillLight.intensity;
            if (rightPage != null) _rightBaseScale = rightPage.localScale;
            if (auraRing != null) _auraBaseScale = auraRing.localScale;
            if (backRing != null) _backBaseScale = backRing.localScale;
            if (witchOrbGlow != null)
            {
                var r = witchOrbGlow.GetComponent<Renderer>();
                if (r != null) _orbGlowMat = r.material;
                _orbGlowBaseScale = witchOrbGlow.localScale;
            }
            if (spellBeam != null)
            {
                var r = spellBeam.GetComponent<Renderer>();
                if (r != null) _beamMat = r.material;
                _beamBaseScale = spellBeam.localScale;
            }
            if (shockwave != null)
            {
                var r = shockwave.GetComponent<Renderer>();
                if (r != null) _shockMat = r.material;
                _shockBaseScale = shockwave.localScale;
            }
            if (witchRoot != null) _witchRootBasePos = witchRoot.localPosition;
            if (witchAura != null) _witchAuraBaseScale = witchAura.localScale;
            if (_beamMat != null) _beamMat.SetColor("_BaseColor", new Color(0.85f, 0.97f, 1f, 0f));
            if (_shockMat != null) _shockMat.SetColor("_BaseColor", new Color(1f, 0.86f, 0.55f, 0f));
            if (ambientParticles != null) { try { ambientParticles.Play(true); } catch { } }
            if (burstParticles != null) { try { burstParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); } catch { } }
            if (orbRoot != null)
            {
                var list = new List<Transform>();
                for (int i = 0; i < orbRoot.childCount; i++) list.Add(orbRoot.GetChild(i));
                orbs = list.ToArray();
            }
            Debug.Log("AB_SCENE refs book=" + (bookRoot != null) + " cover=" + (coverPivot != null) + " open=" + (openGroup != null) + " right=" + (rightPage != null) + " hint=" + (hintQuad != null) + " key=" + (keyLight != null) + " orbs=" + (orbs != null ? orbs.Length : 0) + " witch=" + (witchRoot != null && witchBody != null) + " beam=" + (spellBeam != null) + " shock=" + (shockwave != null));
        }

        private void ApplyVisibility()
        {
            if (openGroup != null) openGroup.localScale = Vector3.one * Mathf.Max(0.0001f, _openScale * 1f);
            if (closedExtras != null) closedExtras.localScale = Vector3.one * Mathf.Max(0.0001f, _closedScale);
            if (rightPage != null) rightPage.localScale = _rightBaseScale * Mathf.Max(0.0001f, _rightScale);
            if (flipPivot != null) flipPivot.localScale = Vector3.one * Mathf.Max(0.0001f, _flipT > 0f && _state == BookState.Flipping ? 1f : 0f);
        }

        private void InitAudio()
        {
            try
            {
                _audio = gameObject.GetComponent<AudioSource>();
                if (_audio == null) _audio = gameObject.AddComponent<AudioSource>();
                _audio.playOnAwake = false;
                _audio.spatialBlend = 0f;
                _audio.volume = 0.55f;
                _clipOpen = MakeClip("open", 0.85f, new[] { 392f, 523.25f, 659.25f }, 0.9f, 3.2f, 0.05f);
                _clipFlip = MakeClip("flip", 0.45f, new[] { 1046.5f, 1318.5f }, 0.6f, 5.5f, 0.35f);
                _clipReveal = MakeClip("reveal", 1.4f, new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 1.0f, 2.6f, 0.0f);
                _clipUi = MakeClip("ui", 0.18f, new[] { 880f, 1320f }, 0.55f, 8f, 0.0f);
                Debug.Log("AB_AUDIO ready clips=4");
            }
            catch (Exception e)
            {
                Debug.Log("AB_AUDIO disabled " + e.Message);
            }
        }

        private static AudioClip MakeClip(string name, float dur, float[] freqs, float amp, float decay, float noise)
        {
            const int sr = 44100;
            int n = Mathf.Max(1, (int)(sr * dur));
            var data = new float[n];
            var rnd = new System.Random(name.GetHashCode());
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float tt = t / dur;
                float env = Mathf.Exp(-decay * tt) * Mathf.Clamp01(t / 0.008f) * Mathf.Clamp01((dur - t) / 0.06f);
                float v = 0f;
                for (int k = 0; k < freqs.Length; k++)
                {
                    float f = freqs[k];
                    float noteDelay = k * 0.045f;
                    float nt = t - noteDelay;
                    if (nt >= 0f)
                    {
                        v += Mathf.Sin(2f * Mathf.PI * f * nt) * 0.42f / (1f + k * 0.35f) * Mathf.Exp(-decay * 0.35f * (nt / dur));
                    }
                }
                if (noise > 0f)
                {
                    float nz = (float)(rnd.NextDouble() * 2.0 - 1.0);
                    v += nz * noise * Mathf.Exp(-6f * tt);
                }
                data[i] = Mathf.Clamp(v * env * amp * 0.55f, -0.98f, 0.98f);
            }
            var clip = AudioClip.Create(name, n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private void PlaySfx(AudioClip clip, float vol)
        {
            if (_audio == null || clip == null) return;
            try { _audio.PlayOneShot(clip, vol); } catch { }
        }

        private void InitInput()
        {
            try
            {
                EnhancedTouchSupport.Enable();
                _inputReady = true;
                Debug.Log("AB_INPUT enhanced_touch_enabled");
            }
            catch (Exception e)
            {
                Debug.Log("AB_INPUT enable_failed " + e.Message);
            }
        }

        private void LoadSave()
        {
            _lastSavedId = PlayerPrefs.GetInt("ab_last_id", -1);
            _count = PlayerPrefs.GetInt("ab_count", 0);
            _history = PlayerPrefs.GetString("ab_history", "");
            Debug.Log("AB_SAVE load last=" + _lastSavedId + " count=" + _count + " historyLen=" + (_history != null ? _history.Length : 0));
        }

        private void DetectAutoDemo()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                    {
                        if (activity != null)
                        {
                            using (var intent = activity.Call<AndroidJavaObject>("getIntent"))
                            {
                                if (intent != null)
                                {
                                    _autoDemo = intent.Call<bool>("getBooleanExtra", "autodemo", false);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log("AB_BOOT intent_error " + e.Message);
            }
#endif
        }

        private int PickNextId()
        {
            var recent = new HashSet<int>();
            if (!string.IsNullOrEmpty(_history))
            {
                foreach (var part in _history.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int v;
                    if (int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) recent.Add(v);
                }
            }
            if (recent.Count >= AnswerCount - 8) recent.Clear();
            int id = _rng.Next(AnswerCount);
            int guard = 0;
            while ((id == _currentId || recent.Contains(id)) && guard++ < 64) id = _rng.Next(AnswerCount);
            return id;
        }

        private void RequestTap(string source)
        {
            if (Time.unscaledTime - _lastTap < 0.35f) return;
            Debug.Log("AB_INPUT tap source=" + source + " state=" + _state + " t=" + _clock.ToString("F2"));
            if (_state == BookState.Closed)
            {
                _lastTap = Time.unscaledTime;
                BeginOpen();
            }
            else if (_state == BookState.Open && _stateTime >= 0.55f)
            {
                _lastTap = Time.unscaledTime;
                BeginFlip();
            }
        }

        private Texture2D LoadPage(int id)
        {
            id = Mathf.Clamp(id, 0, AnswerCount - 1);
            Texture2D tex;
            if (_pageCache.TryGetValue(id, out tex) && tex != null) return tex;
            tex = Resources.Load<Texture2D>("AnswerBook/pages/page_" + id.ToString("D2"));
            if (tex == null) { Debug.Log("AB_ERR page_tex_missing id=" + id); return null; }
            _pageCache[id] = tex;
            _pageOrder.Enqueue(id);
            while (_pageOrder.Count > PageCacheSize)
            {
                int old = _pageOrder.Dequeue();
                Texture2D oldTex;
                if (old != id && _pageCache.TryGetValue(old, out oldTex))
                {
                    _pageCache.Remove(old);
                    if (oldTex != null && oldTex != _currentPageTex && oldTex != _flipTex) Resources.UnloadAsset(oldTex);
                }
            }
            return tex;
        }

        private void EnsureNext()
        {
            if (_nextId < 0 || _nextId == _currentId) _nextId = PickNextId();
        }

        private void PreloadNext()
        {
            EnsureNext();
            LoadPage(_nextId);
            Debug.Log("AB_PRELOAD next=" + _nextId + " cache=" + _pageCache.Count + " memMb=" + MemMb());
        }

        private static int MemMb()
        {
            return (int)(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024));
        }

        private void SetPageTexture(Texture2D tex)
        {
            if (_rightPageMat != null && tex != null) _rightPageMat.SetTexture("_BaseMap", tex);
            _currentPageTex = tex;
        }

        private void BeginOpen()
        {
            _state = BookState.Opening;
            _stateTime = 0f;
            _revealed = false;
            _rightScale = 0f;
            _openScale = 0f;
            _closedScale = 1f;
            _coverT = 0f;
            _currentId = PickNextId();
            SetPageTexture(LoadPage(_currentId));
            _cast = 0.55f;
            PlaySfx(_clipOpen, 0.9f);
            Burst(60);
            Debug.Log("AB_STATE opening id=" + _currentId + " coverTex=" + (_currentPageTex != null));
        }

        private void BeginFlip()
        {
            _state = BookState.Flipping;
            _stateTime = 0f;
            _revealed = false;
            _flipSwapped = false;
            _flipT = 0f;
            EnsureNext();
            _flipTex = _currentPageTex;
            if (_flipMat != null && _currentPageTex != null) _flipMat.SetTexture("_BaseMap", _currentPageTex);
            if (flipPivot != null)
            {
                flipPivot.localRotation = Quaternion.identity;
                flipPivot.localScale = Vector3.one;
            }
            PlaySfx(_clipFlip, 0.8f);
            Debug.Log("AB_STATE flipping from=" + _currentId + " to=" + _nextId);
        }

        private void Reveal()
        {
            if (_revealed) return;
            _revealed = true;
            _pulse = 1f;
            _cast = 1f;
            _count++;
            SaveProgress(_currentId);
            SetHint(true);
            PlaySfx(_clipReveal, 1f);
            Burst(95);
            if (witchOrbGlow != null) BurstAt(witchOrbGlow.position, 36);
            Debug.Log("AB_REVEAL id=" + _currentId + " count=" + _count + " history=" + _history);
        }

        private void SaveProgress(int id)
        {
            _lastSavedId = id;
            PlayerPrefs.SetInt("ab_last_id", id);
            PlayerPrefs.SetInt("ab_count", _count);
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(_history)) parts.AddRange(_history.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
            parts.Insert(0, id.ToString(CultureInfo.InvariantCulture));
            if (parts.Count > 20) parts.RemoveRange(20, parts.Count - 20);
            _history = string.Join(",", parts);
            PlayerPrefs.SetString("ab_history", _history);
            PlayerPrefs.Save();
        }

        private void SetHint(bool open)
        {
            if (_hintMat != null)
            {
                var tex = open ? _hintOpen : _hintIdle;
                if (tex != null) _hintMat.SetTexture("_BaseMap", tex);
            }
        }

        private void Burst(int n)
        {
            BurstAt((bookRoot != null ? bookRoot.position : transform.position) + new Vector3(0f, 0.05f, -0.05f), n);
        }

        private void BurstAt(Vector3 pos, int n)
        {
            if (burstParticles == null) return;
            try
            {
                var ep = new ParticleSystem.EmitParams();
                ep.position = pos;
                ep.velocity = Vector3.zero;
                ep.startLifetime = 1.4f;
                burstParticles.Emit(ep, n);
            }
            catch { }
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _clock += dt;
            HandleInput();
            UpdateState(dt);
            UpdateAmbient(dt);
            UpdateDemo();
            TrackPerf();
        }

        private void HandleInput()
        {
            // Spatial input: tap / pinch anywhere counts as a tap.
            if (_inputReady)
            {
                try
                {
                    var touches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
                    for (int i = 0; i < touches.Count; i++)
                    {
                        SpatialInputState s = SpatialInputSupport.GetInputState(touches[i]);
                        if (s.phase == UnityEngine.InputSystem.TouchPhase.Began)
                        {
                            RequestTap("spatial:" + s.type + ":" + s.interactionId);
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.Log("AB_INPUT poll_error " + e.Message);
                }
            }

            // Editor / simulation fallback.
            try
            {
                var mouse = Mouse.current;
                if (mouse != null && mouse.leftButton.wasPressedThisFrame) RequestTap("mouse");
                var kb = Keyboard.current;
                if (kb != null && kb.spaceKey.wasPressedThisFrame) RequestTap("space");
            }
            catch { }
        }

        private void UpdateState(float dt)
        {
            _stateTime += dt;
            if (_state == BookState.Closed)
            {
                _coverT = Mathf.MoveTowards(_coverT, 0f, dt * 2f);
                _openScale = 0f; _closedScale = 1f; _rightScale = 0f;
                ApplyVisibility();
                return;
            }
            if (_state == BookState.Opening)
            {
                float t = _stateTime;
                float p = Mathf.Clamp01(t / 0.78f);
                _coverT = EaseInOut(p);
                _openScale = Mathf.Clamp01(t / 0.3f);
                _closedScale = 1f - Mathf.Clamp01(t / 0.25f);
                if (t >= 0.52f && !_revealed)
                {
                    _rightScale = 0f;
                    Reveal();
                }
                if (_revealed)
                {
                    _rightScale = EaseOutBack(Mathf.Clamp01((t - 0.52f) / 0.38f));
                }
                ApplyTransform();
                if (t >= 0.98f)
                {
                    _state = BookState.Open;
                    _stateTime = 0f;
                    _coverT = 1f; _rightScale = 1f; _openScale = 1f; _closedScale = 0f;
                    ApplyTransform();
                    Debug.Log("AB_STATE open id=" + _currentId + " count=" + _count);
                    PreloadNext();
                }
                return;
            }
            if (_state == BookState.Flipping)
            {
                float t = _stateTime;
                float p = Mathf.Clamp01(t / 0.62f);
                _flipT = EaseInOut(p);
                if (p >= 0.46f && !_flipSwapped)
                {
                    _flipSwapped = true;
                    Texture2D prevTex = _currentPageTex;
                    _currentId = _nextId;
                    _nextId = -1;
                    SetPageTexture(LoadPage(_currentId));
                    _flipTex = prevTex;
                    _rightScale = 0.82f;
                    Reveal();
                }
                if (_flipSwapped)
                {
                    _rightScale = Mathf.Lerp(0.82f, 1f, Mathf.Clamp01((p - 0.46f) / 0.35f));
                }
                ApplyTransform();
                if (p >= 1f)
                {
                    _state = BookState.Open;
                    _stateTime = 0f;
                    _flipT = 0f; _rightScale = 1f; _flipTex = null;
                    ApplyTransform();
                    Debug.Log("AB_STATE open id=" + _currentId + " count=" + _count);
                    PreloadNext();
                }
                return;
            }
            // Open: settle scales
            _coverT = 1f; _openScale = 1f; _closedScale = 0f;
            _rightScale = Mathf.Lerp(_rightScale, 1f, 1f - Mathf.Exp(-8f * dt));
            ApplyTransform();
        }

        private void ApplyTransform()
        {
            if (coverPivot != null)
            {
                coverPivot.localRotation = Quaternion.Euler(0f, -172f * _coverT, 0f);
                var cp = coverPivot.localPosition; cp.z = 0.078f * _coverT; coverPivot.localPosition = cp;
            }
            if (flipPivot != null)
            {
                if (_state == BookState.Flipping)
                {
                    flipPivot.localScale = Vector3.one;
                    flipPivot.localRotation = Quaternion.Euler(0f, 172f * _flipT, 0f);
                    flipPivot.localPosition = new Vector3(0f, 0f, -0.02f * Mathf.Sin(Mathf.PI * _flipT));
                }
                else
                {
                    flipPivot.localScale = Vector3.one * 0.0001f;
                }
            }
            if (bookRoot != null)
            {
                var p = bookRoot.localPosition;
                float xTarget = Mathf.Lerp(CoverClosedX, CoverOpenX, _coverT);
                p.x = xTarget;
                p.y = _baseY + Mathf.Sin(_clock * 1.15f) * 0.012f;
                bookRoot.localPosition = p;
            }
            ApplyVisibility();
        }

        private void UpdateAmbient(float dt)
        {
            _pulse = Mathf.MoveTowards(_pulse, 0f, dt * 1.6f);
            _cast = Mathf.MoveTowards(_cast, 0f, dt * 1.7f);
            float breath = 0.5f + 0.5f * Mathf.Sin(_clock * 1.6f);
            if (keyLight != null) keyLight.intensity = _keyBase + 0.22f * _pulse + 0.05f * breath;
            if (rimLight != null) rimLight.intensity = _rimBase + 0.03f * Mathf.Sin(_clock * 1.1f + 1.2f) + 0.10f * _pulse;
            if (fillLight != null) fillLight.intensity = _fillBase + 0.02f * Mathf.Sin(_clock * 0.8f + 2.4f);
            if (auraRing != null)
            {
                auraRing.localRotation = Quaternion.Euler(90f, _clock * 10f, 0f);
                float s = 1f + 0.03f * Mathf.Sin(_clock * 1.4f) + 0.12f * _pulse;
                auraRing.localScale = _auraBaseScale * s;
            }
            if (backRing != null)
            {
                backRing.localRotation = Quaternion.Euler(0f, 0f, _clock * 6f);
                float s = 1f + 0.02f * Mathf.Sin(_clock * 0.9f) + 0.08f * _pulse;
                backRing.localScale = _backBaseScale * s;
            }
            if (orbs != null)
            {
                for (int i = 0; i < orbs.Length; i++)
                {
                    if (orbs[i] == null) continue;
                    float phase = _clock * (0.55f + i * 0.08f) + i * 1.7f;
                    float radius = 0.74f + 0.05f * Mathf.Sin(_clock * 0.7f + i);
                    float y = 0.06f + Mathf.Sin(phase * 0.8f + i) * 0.24f;
                    orbs[i].localPosition = new Vector3(Mathf.Cos(phase) * radius, y, Mathf.Sin(phase) * radius * 0.72f);
                    orbs[i].localScale = Vector3.one * (0.026f + 0.011f * Mathf.Sin(phase * 1.7f + i) + 0.02f * _pulse);
                }
            }
            if (hintQuad != null)
            {
                var p = hintQuad.localPosition;
                p.y = -0.415f + Mathf.Sin(_clock * 1.3f + 0.5f) * 0.008f;
                hintQuad.localPosition = p;
            }
            float castAmt = _cast;
            if (witchRoot != null)
            {
                var wp = _witchRootBasePos;
                wp.y += Mathf.Sin(_clock * 0.95f) * 0.014f + 0.012f * castAmt;
                witchRoot.localPosition = wp;
                witchRoot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_clock * 0.6f) * 1.4f + 2.6f * castAmt);
            }
            if (witchAura != null)
            {
                float ws = 1f + 0.035f * Mathf.Sin(_clock * 1.3f) + 0.10f * castAmt;
                witchAura.localScale = _witchAuraBaseScale * ws;
            }
            if (_orbGlowMat != null)
            {
                float og = 0.85f + 0.22f * Mathf.Sin(_clock * 3.4f) + 1.15f * castAmt;
                if (witchOrbGlow != null) witchOrbGlow.localScale = _orbGlowBaseScale * og;
                float oa = Mathf.Clamp01(0.72f + 0.2f * Mathf.Sin(_clock * 3.4f) + 0.55f * castAmt);
                _orbGlowMat.SetColor("_BaseColor", new Color(1f, 0.96f, 0.82f, oa));
            }
            if (_beamMat != null)
            {
                float ba = Mathf.Clamp01(castAmt * 1.35f - 0.08f);
                _beamMat.SetColor("_BaseColor", new Color(0.85f, 0.97f, 1f, ba));
                if (spellBeam != null)
                {
                    float bw = 0.55f + 0.45f * Mathf.Clamp01(castAmt + 0.15f);
                    spellBeam.localScale = new Vector3(_beamBaseScale.x * bw, _beamBaseScale.y, 1f);
                }
            }
            if (_shockMat != null)
            {
                float sp = 1f - _pulse;
                if (shockwave != null) shockwave.localScale = _shockBaseScale * Mathf.Lerp(0.35f, 2.1f, sp);
                _shockMat.SetColor("_BaseColor", new Color(1f, 0.86f, 0.55f, Mathf.Pow(Mathf.Clamp01(_pulse), 1.2f)));
            }
        }

        private void UpdateDemo()
        {
            if (!_autoDemo) return;
            if (_demoIndex < _demoTimes.Length && _clock >= _demoTimes[_demoIndex])
            {
                Debug.Log("AB_DEMO step=" + _demoIndex);
                _demoIndex++;
                RequestTap("autodemo");
            }
        }

        private void TrackPerf()
        {
            _perfFrames++;
            _perfTimer += Time.unscaledDeltaTime;
            if (_perfTimer >= 2f)
            {
                float fps = _perfFrames / _perfTimer;
                Debug.Log("AB_PERF fps=" + fps.ToString("F1") + " frames=" + Time.frameCount + " state=" + _state + " t=" + _clock.ToString("F1") + " memMb=" + MemMb());
                _perfFrames = 0; _perfTimer = 0f;
            }
        }

        private static float EaseInOut(float x)
        {
            x = Mathf.Clamp01(x);
            return x < 0.5f ? 2f * x * x : 1f - Mathf.Pow(-2f * x + 2f, 2f) / 2f;
        }

        private static float EaseOutBack(float x)
        {
            x = Mathf.Clamp01(x);
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }

        private void OnDestroy()
        {
            try
            {
                if (_rightPageMat != null) Destroy(_rightPageMat);
                if (_flipMat != null) Destroy(_flipMat);
                if (_hintMat != null) Destroy(_hintMat);
                if (_auraMat != null) Destroy(_auraMat);
                if (_orbGlowMat != null) Destroy(_orbGlowMat);
                if (_beamMat != null) Destroy(_beamMat);
                if (_shockMat != null) Destroy(_shockMat);
            }
            catch { }
        }
    }
}

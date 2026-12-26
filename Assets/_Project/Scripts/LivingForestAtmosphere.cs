using UnityEngine;

public class LivingForestAtmosphere : MonoBehaviour
{
    [Header("Floating Nature Spores & Fireflies")]
    [SerializeField] private bool spawnAmbientSpores = true;
    [SerializeField] private Vector2 sporeFieldSize = new Vector2(28f, 11f);
    [SerializeField] private float sporeEmissionRate = 10f;

    private void Start()
    {
        if (spawnAmbientSpores)
            CreateAmbientSpores();
    }

    private void CreateAmbientSpores()
    {
        GameObject obj = new GameObject("Ambient_NatureSpores");
        obj.transform.SetParent(transform, false);
        obj.transform.localPosition = Vector3.zero;

        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 8.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.12f, 0.42f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.13f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.49f, 0.90f, 0.42f, 0.78f),
            new Color(0.94f, 0.75f, 0.43f, 0.72f)
        );
        main.maxParticles = 120;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = sporeEmissionRate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(sporeFieldSize.x, sporeFieldSize.y, 0.2f);

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(-0.22f, 0.28f);
        vel.y = new ParticleSystem.MinMaxCurve(0.08f, 0.34f);
        vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.85f, 0.25f), new GradientAlphaKey(0.85f, 0.75f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(g);

        Texture2D tex = new Texture2D(3, 3, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        Color c = Color.white;
        Color soft = new Color(1f, 1f, 1f, 0.45f);
        tex.SetPixels(new[]
        {
            Color.clear, soft, Color.clear,
            soft, c, soft,
            Color.clear, soft, Color.clear
        });
        tex.Apply();

        var tsa = ps.textureSheetAnimation;
        tsa.enabled = true;
        tsa.mode = ParticleSystemAnimationMode.Sprites;
        tsa.AddSprite(Sprite.Create(tex, new Rect(0, 0, 3, 3), new Vector2(0.5f, 0.5f), 16f));

        ParticleSystemRenderer pr = ps.GetComponent<ParticleSystemRenderer>();
        Shader sh = Shader.Find("Sprites/Default");
        if (sh == null) sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        pr.sharedMaterial = new Material(sh);
        pr.sortingOrder = 18;

        ps.Play();
    }
}

public class AnimatedSpriteCycler : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 8f;

    private SpriteRenderer sr;
    private float timer;
    private int index;

    public void Configure(Sprite[] spriteFrames, float framesPerSecond = 8f)
    {
        frames = spriteFrames;
        fps = framesPerSecond;
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr != null && frames != null && frames.Length > 0)
            sr.sprite = frames[0];
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (sr == null || frames == null || frames.Length <= 1 || fps <= 0.01f)
            return;

        timer += Time.deltaTime;
        float step = 1f / fps;
        if (timer >= step)
        {
            timer -= step;
            index = (index + 1) % frames.Length;
            sr.sprite = frames[index];
        }
    }
}

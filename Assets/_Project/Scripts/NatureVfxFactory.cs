using UnityEngine;

public static class NatureVfxFactory
{
    private static Material sharedParticleMaterial;
    private static Sprite cachedLeafSprite;
    private static Sprite cachedSparkSprite;
    private static Sprite cachedDustSprite;
    private static Sprite cachedRingSprite;
    private static Sprite cachedOrbFallbackSprite;

    private static readonly Color NatureDeep = new Color(0.14f, 0.48f, 0.24f, 1f);
    private static readonly Color NatureMid = new Color(0.28f, 0.80f, 0.38f, 1f);
    private static readonly Color NatureBright = new Color(0.62f, 0.96f, 0.46f, 1f);
    private static readonly Color NatureCore = new Color(0.92f, 1f, 0.82f, 1f);
    private static readonly Color FinisherGold = new Color(0.98f, 0.88f, 0.42f, 1f);
    private static readonly Color DustColor = new Color(0.76f, 0.72f, 0.62f, 0.85f);

    public static Sprite GetOrbFallbackSprite()
    {
        if (cachedOrbFallbackSprite != null)
            return cachedOrbFallbackSprite;

        const int size = 20;
        Texture2D tex = CreateBlankTexture(size, size);
        float c = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);

                if (d <= 2.3f)
                    tex.SetPixel(x, y, NatureCore);
                else if (d <= 4.4f)
                    tex.SetPixel(x, y, NatureBright);
                else if (d <= 6.5f)
                    tex.SetPixel(x, y, NatureMid);
                else if (d <= 7.8f)
                    tex.SetPixel(x, y, new Color(0.11f, 0.36f, 0.18f, 0.95f));
                else if (d <= 9.2f && ((x + y) % 2 == 0))
                    tex.SetPixel(x, y, new Color(0.45f, 0.92f, 0.48f, 0.45f));
            }
        }

        tex.Apply();
        cachedOrbFallbackSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
        cachedOrbFallbackSprite.name = "Procedural_NatureOrb";
        return cachedOrbFallbackSprite;
    }

    public static void SpawnAttackSlashParticles(Vector3 worldPos, bool facingLeft, int comboStep)
    {
        float dirX = facingLeft ? -1f : 1f;
        bool isFinisher = comboStep >= 3;

        int leafCount = isFinisher ? 14 : (comboStep == 2 ? 9 : 7);
        SpawnBurst(
            "VFX_AttackLeaves",
            worldPos + new Vector3(dirX * 0.35f, 0.05f, 0f),
            GetLeafSprite(),
            leafCount,
            new ParticleSystem.MinMaxGradient(isFinisher ? FinisherGold : NatureMid, NatureBright),
            minSpeed: isFinisher ? 3.2f : 2.2f,
            maxSpeed: isFinisher ? 6.8f : 4.8f,
            minSize: isFinisher ? 0.14f : 0.11f,
            maxSize: isFinisher ? 0.24f : 0.19f,
            minLife: 0.22f,
            maxLife: isFinisher ? 0.48f : 0.36f,
            gravity: 0.35f,
            coneAngle: isFinisher ? 65f : 38f,
            aimDirection: new Vector2(dirX, comboStep == 2 ? 0.35f : (isFinisher ? 0.2f : 0.05f)),
            sortingOrder: 14
        );

        int sparkCount = isFinisher ? 16 : 9;
        SpawnBurst(
            "VFX_AttackSparks",
            worldPos + new Vector3(dirX * 0.48f, 0.02f, 0f),
            GetSparkSprite(),
            sparkCount,
            new ParticleSystem.MinMaxGradient(NatureCore, isFinisher ? FinisherGold : NatureBright),
            minSpeed: 2.5f,
            maxSpeed: isFinisher ? 7.4f : 5.4f,
            minSize: 0.08f,
            maxSize: isFinisher ? 0.18f : 0.14f,
            minLife: 0.14f,
            maxLife: 0.30f,
            gravity: 0.05f,
            coneAngle: isFinisher ? 80f : 45f,
            aimDirection: new Vector2(dirX, 0.12f),
            sortingOrder: 15
        );

        if (isFinisher)
        {
            SpawnRingPulse(
                worldPos + new Vector3(dirX * 0.55f, -0.05f, 0f),
                new Color(0.75f, 0.98f, 0.48f, 0.92f),
                startScale: 0.25f,
                endScale: 1.55f,
                duration: 0.24f,
                sortingOrder: 13
            );
        }
    }

    public static void SpawnHitImpactSparks(Vector3 worldPos, bool isFinisher)
    {
        SpawnBurst(
            "VFX_HitSparks",
            worldPos,
            GetSparkSprite(),
            count: isFinisher ? 18 : 11,
            color: new ParticleSystem.MinMaxGradient(NatureCore, isFinisher ? FinisherGold : NatureBright),
            minSpeed: 2.8f,
            maxSpeed: isFinisher ? 7.8f : 5.6f,
            minSize: 0.09f,
            maxSize: isFinisher ? 0.20f : 0.15f,
            minLife: 0.14f,
            maxLife: 0.32f,
            gravity: 0.25f,
            coneAngle: 180f,
            aimDirection: Vector2.up,
            sortingOrder: 16
        );

        SpawnRingPulse(
            worldPos,
            isFinisher ? new Color(1f, 0.92f, 0.52f, 0.95f) : new Color(0.68f, 1f, 0.56f, 0.9f),
            startScale: 0.2f,
            endScale: isFinisher ? 1.35f : 0.88f,
            duration: 0.18f,
            sortingOrder: 15
        );
    }

    public static void SpawnDustPuff(Vector3 footWorldPos, int count = 6, float upwardBias = 0.35f)
    {
        SpawnBurst(
            "VFX_DustPuff",
            footWorldPos,
            GetDustSprite(),
            count: count,
            color: new ParticleSystem.MinMaxGradient(DustColor, new Color(0.90f, 0.88f, 0.80f, 0.65f)),
            minSpeed: 0.8f,
            maxSpeed: 2.3f,
            minSize: 0.09f,
            maxSize: 0.17f,
            minLife: 0.18f,
            maxLife: 0.34f,
            gravity: -0.08f,
            coneAngle: 85f,
            aimDirection: new Vector2(0f, upwardBias),
            sortingOrder: 8
        );
    }

    public static void SpawnNatureCastBurst(Vector3 castPos, bool facingLeft)
    {
        float dirX = facingLeft ? -1f : 1f;

        SpawnBurst(
            "VFX_NatureCast",
            castPos,
            GetSparkSprite(),
            count: 14,
            color: new ParticleSystem.MinMaxGradient(NatureCore, NatureMid),
            minSpeed: 2.0f,
            maxSpeed: 5.5f,
            minSize: 0.08f,
            maxSize: 0.16f,
            minLife: 0.16f,
            maxLife: 0.32f,
            gravity: 0f,
            coneAngle: 55f,
            aimDirection: new Vector2(dirX, 0.08f),
            sortingOrder: 15
        );

        SpawnBurst(
            "VFX_NatureCastLeaves",
            castPos,
            GetLeafSprite(),
            count: 6,
            color: new ParticleSystem.MinMaxGradient(NatureMid, NatureBright),
            minSpeed: 1.4f,
            maxSpeed: 3.8f,
            minSize: 0.10f,
            maxSize: 0.17f,
            minLife: 0.22f,
            maxLife: 0.40f,
            gravity: 0.25f,
            coneAngle: 70f,
            aimDirection: new Vector2(dirX, 0.2f),
            sortingOrder: 14
        );

        SpawnRingPulse(
            castPos,
            new Color(0.55f, 0.98f, 0.52f, 0.92f),
            startScale: 0.16f,
            endScale: 0.95f,
            duration: 0.18f,
            sortingOrder: 14
        );
    }

    public static void SpawnProjectileExplosion(Vector3 worldPos)
    {
        SpawnBurst(
            "VFX_OrbExplosionSparks",
            worldPos,
            GetSparkSprite(),
            count: 20,
            color: new ParticleSystem.MinMaxGradient(NatureCore, NatureBright),
            minSpeed: 2.4f,
            maxSpeed: 7.2f,
            minSize: 0.09f,
            maxSize: 0.19f,
            minLife: 0.18f,
            maxLife: 0.38f,
            gravity: 0.15f,
            coneAngle: 180f,
            aimDirection: Vector2.up,
            sortingOrder: 16
        );

        SpawnBurst(
            "VFX_OrbExplosionLeaves",
            worldPos,
            GetLeafSprite(),
            count: 10,
            color: new ParticleSystem.MinMaxGradient(NatureDeep, NatureBright),
            minSpeed: 1.6f,
            maxSpeed: 4.8f,
            minSize: 0.12f,
            maxSize: 0.22f,
            minLife: 0.26f,
            maxLife: 0.52f,
            gravity: 0.4f,
            coneAngle: 180f,
            aimDirection: Vector2.up,
            sortingOrder: 15
        );

        SpawnRingPulse(
            worldPos,
            new Color(0.58f, 1f, 0.52f, 0.95f),
            startScale: 0.24f,
            endScale: 1.45f,
            duration: 0.22f,
            sortingOrder: 15
        );
    }

    public static ParticleSystem CreateProjectileTrail(Transform parent)
    {
        GameObject obj = new GameObject("NatureOrb_Trail");
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = Vector3.zero;

        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.34f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 1.1f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
        main.startColor = new ParticleSystem.MinMaxGradient(NatureCore, NatureMid);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 80;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.rateOverTime = 42f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.12f;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.1f));

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(NatureCore, 0f), new GradientColorKey(NatureMid, 0.5f), new GradientColorKey(NatureDeep, 1f) },
            new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(grad);

        ConfigurePixelRenderer(ps, GetSparkSprite(), 13);
        ps.Play();
        return ps;
    }

    private static void SpawnBurst(
        string name,
        Vector3 worldPos,
        Sprite sprite,
        int count,
        ParticleSystem.MinMaxGradient color,
        float minSpeed,
        float maxSpeed,
        float minSize,
        float maxSize,
        float minLife,
        float maxLife,
        float gravity,
        float coneAngle,
        Vector2 aimDirection,
        int sortingOrder)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = worldPos;

        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.25f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(minLife, maxLife);
        main.startSpeed = new ParticleSystem.MinMaxCurve(minSpeed, maxSpeed);
        main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = color;
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

        var shape = ps.shape;
        if (coneAngle >= 179f)
        {
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.08f;
        }
        else
        {
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = coneAngle;
            shape.radius = 0.06f;
            float angleDeg = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
            obj.transform.rotation = Quaternion.Euler(0f, 0f, angleDeg - 90f);
            shape.rotation = new Vector3(-90f, 0f, 0f);
        }

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.15f));

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.85f, 0.55f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(fade);

        ConfigurePixelRenderer(ps, sprite, sortingOrder);
        ps.Play();
    }

    private static void ConfigurePixelRenderer(ParticleSystem ps, Sprite sprite, int sortingOrder)
    {
        var tsa = ps.textureSheetAnimation;
        tsa.enabled = true;
        tsa.mode = ParticleSystemAnimationMode.Sprites;
        tsa.AddSprite(sprite);

        ParticleSystemRenderer pr = ps.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = GetParticleMaterial();
        pr.sortingOrder = sortingOrder;
        pr.renderMode = ParticleSystemRenderMode.Billboard;
    }

    private static void SpawnRingPulse(Vector3 pos, Color color, float startScale, float endScale, float duration, int sortingOrder)
    {
        GameObject obj = new GameObject("VFX_NatureRing");
        obj.transform.position = pos;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = GetRingSprite();
        sr.color = color;
        sr.sortingOrder = sortingOrder;

        RingPulseBehavior pulse = obj.AddComponent<RingPulseBehavior>();
        pulse.Initialize(sr, color, startScale, endScale, duration);
    }

    private static Material GetParticleMaterial()
    {
        if (sharedParticleMaterial != null)
            return sharedParticleMaterial;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");

        sharedParticleMaterial = new Material(shader);
        sharedParticleMaterial.name = "Coelethe_PixelParticleMat";
        return sharedParticleMaterial;
    }

    private static Texture2D CreateBlankTexture(int width, int height)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        Color[] clear = new Color[width * height];
        tex.SetPixels(clear);
        return tex;
    }

    private static Sprite GetLeafSprite()
    {
        if (cachedLeafSprite != null)
            return cachedLeafSprite;

        Texture2D tex = CreateBlankTexture(6, 6);

        int[,] mask =
        {
            { 0, 0, 0, 1, 1, 0 },
            { 0, 0, 1, 2, 2, 1 },
            { 0, 1, 2, 2, 1, 0 },
            { 0, 1, 2, 1, 0, 0 },
            { 1, 1, 1, 0, 0, 0 },
            { 1, 0, 0, 0, 0, 0 }
        };

        for (int y = 0; y < 6; y++)
            for (int x = 0; x < 6; x++)
                if (mask[5 - y, x] == 2) tex.SetPixel(x, y, Color.white);
                else if (mask[5 - y, x] == 1) tex.SetPixel(x, y, new Color(0.75f, 0.88f, 0.72f, 1f));

        tex.Apply();
        cachedLeafSprite = Sprite.Create(tex, new Rect(0, 0, 6, 6), new Vector2(0.5f, 0.5f), 16f);
        return cachedLeafSprite;
    }

    private static Sprite GetSparkSprite()
    {
        if (cachedSparkSprite != null)
            return cachedSparkSprite;

        Texture2D tex = CreateBlankTexture(5, 5);
        int[,] mask =
        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 2, 1, 0 },
            { 1, 2, 2, 2, 1 },
            { 0, 1, 2, 1, 0 },
            { 0, 0, 1, 0, 0 }
        };

        for (int y = 0; y < 5; y++)
            for (int x = 0; x < 5; x++)
                if (mask[y, x] == 2) tex.SetPixel(x, y, Color.white);
                else if (mask[y, x] == 1) tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.65f));

        tex.Apply();
        cachedSparkSprite = Sprite.Create(tex, new Rect(0, 0, 5, 5), new Vector2(0.5f, 0.5f), 16f);
        return cachedSparkSprite;
    }

    private static Sprite GetDustSprite()
    {
        if (cachedDustSprite != null)
            return cachedDustSprite;

        Texture2D tex = CreateBlankTexture(5, 5);
        int[,] mask =
        {
            { 0, 1, 1, 1, 0 },
            { 1, 2, 2, 2, 1 },
            { 1, 2, 2, 2, 1 },
            { 1, 2, 2, 1, 0 },
            { 0, 1, 1, 0, 0 }
        };

        for (int y = 0; y < 5; y++)
            for (int x = 0; x < 5; x++)
                if (mask[y, x] == 2) tex.SetPixel(x, y, Color.white);
                else if (mask[y, x] == 1) tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.65f));

        tex.Apply();
        cachedDustSprite = Sprite.Create(tex, new Rect(0, 0, 5, 5), new Vector2(0.5f, 0.5f), 16f);
        return cachedDustSprite;
    }

    private static Sprite GetRingSprite()
    {
        if (cachedRingSprite != null)
            return cachedRingSprite;

        const int size = 18;
        Texture2D tex = CreateBlankTexture(size, size);
        float c = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                if (d >= 6.4f && d <= 8.2f)
                    tex.SetPixel(x, y, Color.white);
                else if (d >= 5.5f && d < 6.4f)
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.45f));
            }
        }

        tex.Apply();
        cachedRingSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 24f);
        return cachedRingSprite;
    }

    private sealed class RingPulseBehavior : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Color baseColor;
        private float startScale;
        private float endScale;
        private float duration;
        private float elapsed;

        public void Initialize(SpriteRenderer renderer, Color color, float fromScale, float toScale, float life)
        {
            sr = renderer;
            baseColor = color;
            startScale = fromScale;
            endScale = toScale;
            duration = Mathf.Max(0.04f, life);
            transform.localScale = Vector3.one * startScale;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easeOut = 1f - (1f - t) * (1f - t);

            float s = Mathf.Lerp(startScale, endScale, easeOut);
            transform.localScale = Vector3.one * s;

            if (sr != null)
            {
                Color c = baseColor;
                c.a = baseColor.a * (1f - t);
                sr.color = c;
            }

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}

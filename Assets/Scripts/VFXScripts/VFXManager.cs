using UnityEngine;

public class VFXManager : MonoBehaviour
{
    private static VFXManager _instance;

    public static VFXManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<VFXManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("VFXManager");
                    _instance = go.AddComponent<VFXManager>();
                }
            }
            return _instance;
        }
    }

    private Material particleMat;
    private ParticleSystem diamondPs;
    private ParticleSystem stackPs;
    private ParticleSystem splashPs;
    private ParticleSystem confettiPs;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitSystems();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void InitSystems()
    {
        Shader shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        particleMat = new Material(shader);

        diamondPs = CreateBurstSystem("DiamondBurst", new Color(0.25f, 0.92f, 1f, 1f), new Color(1f, 0.88f, 0.25f, 1f), 0.18f, 3.8f, 0.45f, 0.5f);
        stackPs = CreateBurstSystem("StackBurst", new Color(0.65f, 0.95f, 1f, 1f), Color.white, 0.16f, 2.8f, 0.35f, 0.2f);
        splashPs = CreateBurstSystem("WaterSplash", new Color(0.2f, 0.65f, 1f, 1f), new Color(0.85f, 0.95f, 1f, 1f), 0.2f, 4.5f, 0.55f, 1.4f);
        confettiPs = CreateConfettiSystem("ConfettiBurst");
    }

    private ParticleSystem CreateBurstSystem(string systemName, Color colorA, Color colorB, float size, float speed, float lifetime, float gravity)
    {
        GameObject child = new GameObject(systemName);
        child.transform.SetParent(transform, false);
        ParticleSystem ps = child.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 0.6f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.7f, lifetime);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
        main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.enabled = false;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = particleMat;

        return ps;
    }

    private ParticleSystem CreateConfettiSystem(string systemName)
    {
        GameObject child = new GameObject(systemName);
        child.transform.SetParent(transform, false);
        ParticleSystem ps = child.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 1.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.2f, 2.0f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.26f);
        main.gravityModifier = 0.9f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        Gradient grad = new Gradient();
        grad.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(1f, 0.25f, 0.35f), 0f),
                new GradientColorKey(new Color(1f, 0.85f, 0.15f), 0.33f),
                new GradientColorKey(new Color(0.2f, 0.9f, 0.45f), 0.66f),
                new GradientColorKey(new Color(0.25f, 0.65f, 1f), 1f)
            },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
        );
        main.startColor = new ParticleSystem.MinMaxGradient(grad);

        var emission = ps.emission;
        emission.enabled = false;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 35f;
        shape.radius = 0.4f;

        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-180f, 180f);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = particleMat;

        return ps;
    }

    public void PlayDiamondBurst(Vector3 pos)
    {
        EmitAt(diamondPs, pos, 14);
    }

    public void PlayStackBurst(Vector3 pos)
    {
        EmitAt(stackPs, pos, 10);
    }

    public void PlayWaterSplash(Vector3 pos)
    {
        EmitAt(splashPs, pos, 18);
    }

    public void PlayConfetti(Vector3 pos)
    {
        if (confettiPs == null) return;
        confettiPs.transform.position = pos;
        confettiPs.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        confettiPs.Emit(45);
    }

    private static void EmitAt(ParticleSystem ps, Vector3 pos, int count)
    {
        if (ps == null) return;
        ps.transform.position = pos;
        ps.Emit(count);
    }
}

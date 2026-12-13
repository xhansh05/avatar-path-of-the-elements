using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private int damage = 1;
    private bool hasHit;

    [SerializeField] private Material fireMaterial;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
        if (fireMaterial != null) CreateFireTrail();
    }

    private void CreateFireTrail()
    {
        var trail = new GameObject("Fire Trail");
        trail.transform.SetParent(transform, false);
        var sparks = trail.AddComponent<ParticleSystem>();
        sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        sparks.GetComponent<ParticleSystemRenderer>().sharedMaterial = fireMaterial;

        var main = sparks.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Local;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.36f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.48f, 0.85f);
        main.startSpeed = 0.85f;
        main.maxParticles = 160;

        var shape = sparks.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.06f;
        var emission = sparks.emission;
        emission.rateOverTime = 390f;

        var heat = new Gradient();
        heat.SetKeys(new[]
        {
            new GradientColorKey(new Color(1f, 0.95f, 0.4f), 0f),
            new GradientColorKey(new Color(1f, 0.35f, 0f), 0.4f),
            new GradientColorKey(Color.red, 1f)
        }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        var color = sparks.colorOverLifetime;
        color.enabled = true;
        color.color = heat;
        var size = sparks.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
        sparks.Play();
        sparks.Emit(12);
    }

    private void FixedUpdate()
    {
        transform.Translate(Vector3.forward * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        hasHit = true;
        health.TakeDamage(damage);
        Destroy(gameObject);
    }
}

using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class JellyMesh : MonoBehaviour
{
    [Header("Jiggle Settings")]
    public float intensity = 1.5f;   // How strongly impacts and movement shake the pig
    public float mass = 1f;          // Higher = slower, heavier wobble
    public float stiffness = 15f;    // Lower = softer, looser jelly
    public float damping = 0.65f;    // Higher = stops wobbling faster (keep between 0.5 and 0.9)
    public float maxStretch = 0.3f;  // Limits how far vertices can stretch in world units

    private Mesh mesh;
    private Vector3[] originalVertices;
    private Vector3[] currentVertices;
    private Vector3[] vertexVelocities;

    private Vector3 lastPosition;
    private Vector3 lastVelocity;
    private float meshScale;
    private float minBoundsY;
    private float boundsHeight;

    void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        originalVertices = mesh.vertices;
        currentVertices = new Vector3[originalVertices.Length];
        vertexVelocities = new Vector3[originalVertices.Length];
        System.Array.Copy(originalVertices, currentVertices, originalVertices.Length);

        lastPosition = transform.position;
        meshScale = Mathf.Max(transform.lossyScale.x, 0.0001f);

        // Cache original mesh height bounds so they don't shift while deforming
        minBoundsY = mesh.bounds.min.y;
        boundsHeight = Mathf.Max(mesh.bounds.size.y, 0.0001f);
    }

    void FixedUpdate()
    {
        // Calculate sudden changes in movement (inertia)
        Vector3 currentVelocity = (transform.position - lastPosition) / Time.fixedDeltaTime;
        Vector3 acceleration = (currentVelocity - lastVelocity) / Time.fixedDeltaTime;
        Vector3 localAccel = transform.InverseTransformDirection(acceleration);

        lastPosition = transform.position;
        lastVelocity = currentVelocity;

        float maxLocalStretch = maxStretch / meshScale;

        for (int i = 0; i < currentVertices.Length; i++)
        {
            // Top of the pig wobbles more than the bottom
            float normalizedY = Mathf.Clamp01((originalVertices[i].y - minBoundsY) / boundsHeight);
            vertexVelocities[i] -= localAccel * (intensity * 0.01f) * normalizedY;

            // Spring force pulling back to original shape
            Vector3 displacement = currentVertices[i] - originalVertices[i];
            Vector3 force = -stiffness * displacement;

            // Apply velocity and damping
            vertexVelocities[i] += (force / mass) * Time.fixedDeltaTime;
            vertexVelocities[i] *= Mathf.Pow(1f - damping, Time.fixedDeltaTime * 10f);
            currentVertices[i] += vertexVelocities[i] * Time.fixedDeltaTime;

            // Prevent vertices from stretching too far and turning inside-out
            Vector3 newDisplacement = currentVertices[i] - originalVertices[i];
            if (newDisplacement.magnitude > maxLocalStretch)
            {
                currentVertices[i] = originalVertices[i] + newDisplacement.normalized * maxLocalStretch;
            }
        }

        mesh.vertices = currentVertices;
        mesh.RecalculateNormals();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.contacts.Length > 0)
        {
            Vector3 hitPoint = collision.contacts[0].point;
            float impactForce = collision.relativeVelocity.magnitude * intensity;
            ApplyImpact(hitPoint, impactForce);
        }
    }

    public void ApplyImpact(Vector3 impactPoint, float force)
    {
        Vector3 localPoint = transform.InverseTransformPoint(impactPoint);
        float scaledForce = force / meshScale;

        for (int i = 0; i < currentVertices.Length; i++)
        {
            Vector3 dir = currentVertices[i] - localPoint;
            float worldDistance = dir.magnitude * meshScale;
            float attenuatedForce = scaledForce / (1f + worldDistance * 0.5f);
            vertexVelocities[i] += dir.normalized * attenuatedForce;
        }
    }
}
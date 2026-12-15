using UnityEngine;

public class AjaKehaa : MonoBehaviour
{
    [Header("Liikkuminen")]
    public float nopeus = 3f;
    public float kaantonopeus = 30f;
    [Tooltip("Oscar-mallissa vihre‰ Y-akseli osoittaa eteenp‰in")]
    public Vector3 eteenpainSuunta = Vector3.up;
    [Tooltip("K‰‰ntyminen maailman pystyakselin ymp‰ri")]
    public Vector3 kaantoAkseli = Vector3.up;

    [Header("Renkaat")]
    public Transform[] renkaat;
    public float renkaanSade = 0.3f;
    public Vector3 pyorimisAkseli = Vector3.up;

    void Update()
    {
        // 1. Liikuta eteenp‰in objektin oman akselin suuntaan (Oscarilla Vector3.up)
        transform.Translate(eteenpainSuunta * nopeus * Time.deltaTime, Space.Self);

        // 2. K‰‰nn‰ laitetta maailman pystyakselin (Space.World) ymp‰ri, jotta se pysyy maan pinnalla
        transform.Rotate(kaantoAkseli * kaantonopeus * Time.deltaTime, Space.World);

        // 3. Laske renkaiden pyˆriminen
        float matka = nopeus * Time.deltaTime;
        float kulma = (matka / (2f * Mathf.PI * renkaanSade)) * 360f;

        foreach (Transform rengas in renkaat)
        {
            if (rengas != null)
            {
                rengas.Rotate(pyorimisAkseli * kulma, Space.Self);
            }
        }
    }

    // Piirt‰‰ ajoradan keh‰n Scene-n‰kym‰‰n (Debug/Gizmos)
    void OnDrawGizmos()
    {
        if (Mathf.Approximately(kaantonopeus, 0f)) return;

        // Lasketaan ympyr‰n s‰de kaavalla: R = nopeus / kulmanopeus (radiaaneina)
        float radiaanitSekunnissa = kaantonopeus * Mathf.Deg2Rad;
        float ympyranSade = Mathf.Abs(nopeus / radiaanitSekunnissa);

        // Muutetaan paikallinen eteenp‰in-suunta maailman koordinaateiksi
        Vector3 maailmanEteen = transform.TransformDirection(eteenpainSuunta).normalized;
        // Lasketaan suunta ympyr‰n keskipisteeseen
        Vector3 sivuSuunta = Vector3.Cross(Vector3.up, maailmanEteen).normalized;
        if (kaantonopeus < 0) sivuSuunta = -sivuSuunta;

        Vector3 keskipiste = transform.position + sivuSuunta * ympyranSade;

        // Piirret‰‰n keltainen keh‰ viivoista
        Gizmos.color = Color.yellow;
        int pisteet = 60;
        Vector3 edellinenPiste = keskipiste + (-sivuSuunta * ympyranSade);

        for (int i = 1; i <= pisteet; i++)
        {
            float kulma = (i / (float)pisteet) * 360f * Mathf.Deg2Rad;
            Vector3 suuntaKeskipisteesta = (-sivuSuunta * Mathf.Cos(kulma)) + (maailmanEteen * Mathf.Sin(kulma));
            Vector3 seuraavaPiste = keskipiste + suuntaKeskipisteesta * ympyranSade;

            Gizmos.DrawLine(edellinenPiste, seuraavaPiste);
            edellinenPiste = seuraavaPiste;
        }
    }
}

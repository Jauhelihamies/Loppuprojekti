using UnityEngine;

public class AjaKehaa : MonoBehaviour
{
    [Header("Liikkuminen")]
    public float nopeus = 3f;          // Etenemisnopeus
    public float kaantonopeus = 30f;   // Kääntymisnopeus (määrää ympyrän koon)

    [Header("Renkaat")]
    public Transform[] renkaat;        // Vedä kaikki 4 rengasta tähän listaan
    public float renkaanSade = 0.3f;   // Renkaan säde metreinä (vaikuttaa pyörimisnopeuteen)
    public Vector3 pyorimisAkseli = Vector3.up; // Vaihda, jos rengas pyörii väärin päin (esim. Vector3.right tai Vector3.forward)

    void Update()
    {
        // 1. Liikuta koko laitetta eteenpäin
        transform.Translate(Vector3.forward * nopeus * Time.deltaTime);

        // 2. Käännä laitetta tasaisesti, jolloin se ajaa kehää
        transform.Rotate(Vector3.up * kaantonopeus * Time.deltaTime);

        // 3. Laske renkaiden pyörimisnopeus suhteessa etenemisnopeuteen
        float matka = nopeus * Time.deltaTime;
        float kulma = (matka / (2f * Mathf.PI * renkaanSade)) * 360f;

        // Pyöritä jokaista listassa olevaa rengasta
        foreach (Transform rengas in renkaat)
        {
            if (rengas != null)
            {
                rengas.Rotate(pyorimisAkseli * kulma, Space.Self);
            }
        }
    }
}

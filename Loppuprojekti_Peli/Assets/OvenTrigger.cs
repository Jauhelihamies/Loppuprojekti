using System.Collections;
using UnityEngine;

public class OvenTrigger : MonoBehaviour
{
    [HideInInspector]
    public OvenController ovenController;

    private void OnTriggerEnter(Collider other)
    {
        if (ovenController != null && other.CompareTag("ICE"))
        {
            // Aloitetaan oven sulkeminen viiveell‰
            ovenController.TriggerCloseWithDelay();

            // Aloitetaan j‰‰n sulamisprosessi
            StartCoroutine(MeltAndTransformIce(other.gameObject));
        }
    }

    private IEnumerator MeltAndTransformIce(GameObject iceObject)
    {
        // Odotetaan, ett‰ ovi ehtii menn‰ kiinni (viive + pieni hetki)
        yield return new WaitForSeconds(ovenController.closeDelay + 0.5f);

        // Jos j‰‰ on poistettu tai kadonnut sill‰ v‰lin, lopetetaan
        if (iceObject == null) yield break;

        Vector3 startScale = iceObject.transform.localScale;
        float elapsed = 0f;
        float duration = ovenController.meltDuration;

        // Kutistetaan j‰‰objektia kohti nollaa
        while (elapsed < duration)
        {
            if (iceObject == null) yield break;

            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            iceObject.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);
            yield return null;
        }

        // Kun j‰‰ on t‰ysin kutistunut, luodaan uusi prefab sen paikalle
        if (iceObject != null)
        {
            if (ovenController.meltedPrefab != null)
            {
                Instantiate(
                    ovenController.meltedPrefab,
                    iceObject.transform.position,
                    iceObject.transform.rotation
                );
            }

            // Tuhotaan alkuper‰inen j‰‰objekti
            Destroy(iceObject);
        }
    }
}

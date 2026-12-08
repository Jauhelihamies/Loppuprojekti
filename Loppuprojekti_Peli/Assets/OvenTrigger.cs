using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OvenTrigger : MonoBehaviour
{
    [HideInInspector]
    public OvenController ovenController;

    // Pit‰‰ kirjaa j‰ist‰, jotka ovat jo sulamassa (est‰‰ tuplak‰ynnistykset)
    private HashSet<GameObject> meltingObjects = new HashSet<GameObject>();

    private void OnTriggerStay(Collider other)
    {
        if (ovenController == null || !ovenController.HasBeenOpenedOnce) return;

        // Haetaan varsinainen p‰‰objekti (jos collider on lapsiobjektissa)
        GameObject targetObj = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;

        // Tarkistetaan tagi (joko colliderista tai p‰‰objektista) ja ettei objekti ole jo sulamassa
        if ((other.CompareTag("ICE") || targetObj.CompareTag("ICE")) && !meltingObjects.Contains(targetObj))
        {
            meltingObjects.Add(targetObj);
            ovenController.TriggerCloseWithDelay();
            StartCoroutine(MeltAndTransformIce(targetObj));
        }
    }

    private IEnumerator MeltAndTransformIce(GameObject iceObject)
    {
        // Odotetaan sulkemisviive + pieni hetki, jotta ovi ehtii kiinni
        yield return new WaitForSeconds(ovenController.closeDelay + 0.5f);

        if (iceObject == null) yield break;

        Vector3 startScale = iceObject.transform.localScale;
        float elapsed = 0f;
        float duration = ovenController.meltDuration;

        // Kutistetaan objektia tasaisesti
        while (elapsed < duration)
        {
            if (iceObject == null) yield break;

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);

            iceObject.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);
            yield return null;
        }

        // Kun kutistuminen on valmis, luodaan uusi prefab ja tuhotaan j‰‰
        if (iceObject != null)
        {
            iceObject.transform.localScale = Vector3.zero;

            if (ovenController.meltedPrefab != null)
            {
                Instantiate(
                    ovenController.meltedPrefab,
                    iceObject.transform.position,
                    iceObject.transform.rotation
                );
            }

            meltingObjects.Remove(iceObject);
            Destroy(iceObject);
        }
    }
}

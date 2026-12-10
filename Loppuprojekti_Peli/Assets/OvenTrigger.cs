using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OvenTrigger : MonoBehaviour
{
    [HideInInspector]
    public OvenController ovenController;

    // Pit‰‰ kirjaa kaikista sulamassa olevista kuutioista (oikeista ja v‰‰rist‰)
    private HashSet<GameObject> meltingObjects = new HashSet<GameObject>();

    private void OnTriggerStay(Collider other)
    {
        if (ovenController == null || !ovenController.HasBeenOpenedOnce) return;

        // Haetaan p‰‰objekti
        GameObject targetObj = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;

        // Jos objekti on jo sulamassa, ei tehd‰ mit‰‰n
        if (meltingObjects.Contains(targetObj)) return;

        // Tarkistetaan onko kyseess‰ oikea vai v‰‰r‰ j‰‰
        bool isRealIce = other.CompareTag("ICE") || targetObj.CompareTag("ICE");
        bool isFakeIce = other.CompareTag("FAKE_ICE") || targetObj.CompareTag("FAKE_ICE");

        if (isRealIce || isFakeIce)
        {
            meltingObjects.Add(targetObj);

            // Suljetaan ovi (vain jos se on auki, ettei ajastin nollaannu jokaisesta kuutiosta)
            ovenController.TriggerCloseWithDelay();

            // K‰ynnistet‰‰n sulaminen ja v‰litet‰‰n tieto siit‰, spawnataanko prefab
            StartCoroutine(MeltAndTransformIce(targetObj, isRealIce));
        }
    }

    private IEnumerator MeltAndTransformIce(GameObject iceObject, bool spawnPrefab)
    {
        // Odotetaan, ett‰ ovi sulkeutuu
        yield return new WaitForSeconds(ovenController.closeDelay + 0.5f);

        if (iceObject == null) yield break;

        // UUSI: Soitetaan sulamis‰‰ni heti kun sulaminen alkaa
        ovenController.PlayMeltSound();

        Vector3 startScale = iceObject.transform.localScale;
        float elapsed = 0f;
        float duration = ovenController.meltDuration;
        // Kutistetaan kuutiota (toimii samalla tavalla molemmille tageille)
        while (elapsed < duration)
        {
            if (iceObject == null) yield break;

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);

            iceObject.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);
            yield return null;
        }

        // Kun kutistuminen on valmis
        if (iceObject != null)
        {
            iceObject.transform.localScale = Vector3.zero;

            // Luodaan prefab VAIN jos kyseess‰ oli oikea "ICE"-tagi
            if (spawnPrefab && ovenController.meltedPrefab != null)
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

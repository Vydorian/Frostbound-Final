using UnityEngine;
using System.Collections;

public class PlayerShield : MonoBehaviour
{
    public bool shieldActive = false;
    public float shieldDuration = 10f;
    public GameObject shieldVisual;

    private Coroutine shieldTimer;

    public void ActivateShield()
    {
        if (shieldTimer != null)
            StopCoroutine(shieldTimer);

        shieldTimer = StartCoroutine(ShieldCountdown());
    }

    private IEnumerator ShieldCountdown()
    {
        shieldActive = true;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        yield return new WaitForSeconds(shieldDuration);

        shieldActive = false;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        shieldTimer = null;
    }
}
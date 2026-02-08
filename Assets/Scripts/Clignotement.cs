using UnityEngine;
using System.Collections;

public class Clignotement : MonoBehaviour
{
    public float duree = 2f; // Durée totale du clignotement
    public float frequence = 0.1f; // Fréquence (intervalle entre ON/OFF)

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(FaireClignoter());
    }

    IEnumerator FaireClignoter()
    {
        float tempsEcoule = 0f;

        while (tempsEcoule < duree)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(frequence);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(frequence);

            tempsEcoule += frequence * 2;
        }

        // Fin du clignotement, on laisse le sprite visible
        spriteRenderer.enabled = true;
    }
}

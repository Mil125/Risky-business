using System.Collections;
using UnityEngine;

public class Dice : MonoBehaviour
{
    [Header("Dice visuals")]
    public Sprite[] diceSides;          // 6 sprite'ów kostki (1–6)
    public SpriteRenderer spriteRenderer;

    [Header("State")]
    public bool isRolling = false;      // informacja, czy kostka się kręci
    public int lastResult = 1;          // ostatni wynik rzutu (1–6)

    private void Start()
    {
        // Na start pokaż 1 (albo dowolny)
        if (diceSides != null && diceSides.Length > 0)
        {
            spriteRenderer.sprite = diceSides[0];
        }
    }

    private void OnMouseDown()
    {
        // Kliknięcie kostki
        if (!isRolling)
        {
            StartCoroutine(RollDice());
        }
    }

    private IEnumerator RollDice()
    {
        isRolling = true;

        // prosta animacja "losowania"
        for (int i = 0; i < 25; i++)
        {
            int randomSide = Random.Range(0, 6);
            spriteRenderer.sprite = diceSides[randomSide];
            yield return new WaitForSeconds(0.07f);
        }

        // Prawdziwy wynik rzutu (1–6)
        lastResult = Random.Range(1, 7);
        spriteRenderer.sprite = diceSides[lastResult - 1];

        isRolling = false;

        // 🚀 POWIADOM GAME MANAGERA O WYNIKU RZUTU
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnDiceRolled(lastResult);
        }
        else
        {
            Debug.LogWarning("Brak GameManager.Instance — upewnij się, że GameManager jest w scenie!");
        }
    }
}

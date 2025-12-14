using UnityEngine;

public class PawnSelector : MonoBehaviour
{
    private void OnMouseDown()
    {
        // po kliknięciu w pionek, ustaw go jako aktywny
        GameManager.Instance.SetActivePiece(GetComponent<PieceMovement>());
        Debug.Log("Wybrano pionek: " + name);

        // przeniesienie pionka na statek
        GameManager.Instance.PlacePieceOnShip();
    }
}

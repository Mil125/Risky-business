using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceMovement : MonoBehaviour
{
    public enum Route
    {
        None,
        Blue,
        Red
    }

    [Header("Ścieżki tras")]
    public List<Transform> bluePath;  // przypiszesz w Inspectorze
    public List<Transform> redPath;   // przypiszesz w Inspectorze

    [Header("Stan pionka")]
    public Route currentRoute = Route.None;
    public int currentIndex = 0;      // indeks w activePath
    public bool isMoving = false;

    private List<Transform> activePath;   
    public float moveSpeed = 4f;

    [Header("Statek (pozycja startowa)")]
    public Transform shipPosition;    // transform statku (może być B_Node_0_Ship)

    // Czy pionek stoi aktualnie na statku?
    public bool IsOnShip()
    {
        return currentRoute == Route.None;
    }

    // Ustaw trasę po wyborze (tylko gdy jesteśmy na statku)
    public void SetRoute(Route route)
    {
        if (!IsOnShip()) return;  // trasę wybieramy tylko gdy startujemy ze statku

        currentRoute = route;

        switch (currentRoute)
        {
            case Route.Blue:
                activePath = bluePath;
                break;
            case Route.Red:
                activePath = redPath;
                break;
        }

        currentIndex = 0;                 // zaczynamy od indexu 0 (statek)
        // upewnij się, że pionek stoi dokładnie na starcie ścieżki:
        if (activePath != null && activePath.Count > 0)
        {
            transform.position = activePath[0].position;
        }
    }

    // Wywoływane po rzucie kostką
    public void MoveSteps(int steps)
    {
        if (IsOnShip())
        {
            Debug.Log("Pionek jest na statku – najpierw wybierz trasę klikając pierwsze pole.");
            return;
        }

        if (activePath == null || activePath.Count == 0) return;
        if (isMoving) return;

        StartCoroutine(MoveRoutine(steps));
    }

    private IEnumerator MoveRoutine(int steps)
    {
        isMoving = true;

        for (int i = 0; i < steps; i++)
        {
            // Jeśli już jesteśmy na ostatnim polu (dolar) – kończymy
            if (currentIndex >= activePath.Count - 1)
            {
                break;
            }

            int nextIndex = currentIndex + 1;
            Vector3 start = transform.position;
            Vector3 end = activePath[nextIndex].position;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * moveSpeed;
                transform.position = Vector3.Lerp(start, end, t);
                yield return null;
            }

            currentIndex = nextIndex;
            yield return new WaitForSeconds(0.05f);
        }

        // Jeśli stanęliśmy na ostatnim polu ścieżki (dolar) -> wracamy na statek
        if (currentIndex >= activePath.Count - 1)
        {
            Debug.Log("Dotarłeś do dolara – wracasz na statek.");
            yield return new WaitForSeconds(0.2f);

            // teleport na statek
            if (shipPosition != null)
            {
                transform.position = shipPosition.position;
            }

            // reset stanu
            currentRoute = Route.None;
            activePath = null;
            currentIndex = 0;
        }

        isMoving = false;
    }
}

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Aktywny pionek gracza")]
    public PieceMovement activePiece;

    [Header("Rzut kostką")]
    public int lastDiceValue = 0;
    public bool waitingForRouteChoice = false;

    private void Awake()
    {
        Instance = this;
    }

    // ---------------------------------------------------------
    // 1) Ustawienie aktywnego pionka (wybieranie pionka)
    // ---------------------------------------------------------
    public void SetActivePiece(PieceMovement piece)
    {
        activePiece = piece;
        Debug.Log("Aktywny pionek ustawiony na: " + piece.name);
    }

    // ---------------------------------------------------------
    // 2) Przenoszenie pionka na statek
    // ---------------------------------------------------------
    public void PlacePieceOnShip()
    {
        if (activePiece != null)
        {
            activePiece.transform.position = activePiece.shipPosition.position;
            activePiece.currentRoute = PieceMovement.Route.None;
            activePiece.currentIndex = 0;

            Debug.Log("Pionek przeniesiony na statek.");
        }
    }

    // ---------------------------------------------------------
    // 3) Logika po rzuceniu kostką
    // ---------------------------------------------------------
    public void OnDiceRolled(int value)
    {
        if (activePiece == null)
        {
            Debug.Log("Najpierw wybierz pionek!");
            return;
        }

        lastDiceValue = value;

        if (activePiece.IsOnShip())
        {
            waitingForRouteChoice = true;
            Debug.Log($"Wyrzucono {value}. Kliknij BlueStart lub RedStart aby wybrać trasę.");
        }
        else
        {
            activePiece.MoveSteps(value);
        }
    }

    // ---------------------------------------------------------
    // 4) Kliknięcie pola wyboru trasy
    // ---------------------------------------------------------
    public void OnStartTileClicked(Tile tile)
    {
        if (!waitingForRouteChoice) return;
        if (!activePiece.IsOnShip()) return;

        if (tile.tileType == Tile.TileType.BlueStart)
        {
            Debug.Log("Wybrano NIEBIESKĄ trasę");
            activePiece.SetRoute(PieceMovement.Route.Blue);
        }
        else if (tile.tileType == Tile.TileType.RedStart)
        {
            Debug.Log("Wybrano CZERWONĄ trasę");
            activePiece.SetRoute(PieceMovement.Route.Red);
        }
        else
        {
            return;
        }

        waitingForRouteChoice = false;

        activePiece.MoveSteps(lastDiceValue);
    }

    // ---------------------------------------------------------
    // 5) Obsługa kliknięcia w pole
    // ---------------------------------------------------------
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

            if (hit.collider != null)
            {
                Tile tile = hit.collider.GetComponent<Tile>();

                if (tile != null)
                {
                    OnStartTileClicked(tile);
                }
            }
        }
    }
}

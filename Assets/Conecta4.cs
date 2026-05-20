using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Conecta4MonteCarlo : MonoBehaviour
{
    public Transform[] columnas;

    [Header("UI")]
    public Text mensajeTexto;

    private int filas;
    private int columnasCantidad;

    // 0 = vacío
    // 1 = jugador
    // 2 = IA
    private int[,] tablero;

    private bool turnoJugador = true;
    private bool juegoTerminado = false;

    [Header("Monte Carlo")]
    public int simulacionesPorMovimiento = 200;

    void Start()
    {
        columnasCantidad = columnas.Length;
        filas = columnas[0].childCount;

        tablero = new int[filas, columnasCantidad];

        // Ocultar todas las fichas
        for (int c = 0; c < columnasCantidad; c++)
        {
            for (int f = 0; f < filas; f++)
            {
                columnas[c].GetChild(f).gameObject.SetActive(false);
            }
        }

        if (mensajeTexto != null)
            mensajeTexto.text = "";
    }

    void Update()
    {
        if (juegoTerminado)
            return;

        // Turno del jugador
        if (turnoJugador)
        {
            for (int i = 0; i < columnasCantidad; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    if (ColocarFicha(i, 1))
                    {
                        if (!juegoTerminado)
                        {
                            turnoJugador = false;

                            // IA juega automáticamente
                            Invoke(nameof(TurnoIA), 0.5f);
                        }
                    }
                }
            }
        }
    }

    // ==================================================
    // COLOCAR FICHA
    // ==================================================
    bool ColocarFicha(int columna, int jugador)
    {
        for (int fila = 0; fila < filas; fila++)
        {
            if (tablero[fila, columna] == 0)
            {
                tablero[fila, columna] = jugador;

                Transform ficha = columnas[columna].GetChild(fila);

                ficha.gameObject.SetActive(true);

                SpriteRenderer sr = ficha.GetComponent<SpriteRenderer>();

                // Color de ficha
                if (jugador == 1)
                    sr.color = Color.red;
                else
                    sr.color = Color.blue;

                // =========================================
                // VERIFICAR SI CONECTÓ 4
                // =========================================
                if (VerificarVictoria(tablero, fila, columna, jugador))
                {
                    juegoTerminado = true;

                    // GANA JUGADOR
                    if (jugador == 1)
                    {
                        Debug.Log("🎉 EL JUGADOR CONECTÓ 4 Y GANÓ 🎉");

                        if (mensajeTexto != null)
                            mensajeTexto.text = "¡EL JUGADOR GANÓ!";
                    }
                    // GANA IA
                    else
                    {
                        Debug.Log("🤖 LA IA CONECTÓ 4 Y GANÓ 🤖");

                        if (mensajeTexto != null)
                            mensajeTexto.text = "¡LA IA GANÓ!";
                    }

                    return true;
                }

                // =========================================
                // EMPATE
                // =========================================
                if (TableroLleno(tablero))
                {
                    juegoTerminado = true;

                    Debug.Log("TABLERO LLENO - EMPATE");

                    if (mensajeTexto != null)
                        mensajeTexto.text = "EMPATE";
                }

                return true;
            }
        }

        Debug.Log("COLUMNA LLENA");

        return false;
    }

    // ==================================================
    // IA MONTE CARLO
    // ==================================================
    void TurnoIA()
    {
        if (juegoTerminado)
            return;

        List<int> disponibles = ObtenerColumnasDisponibles(tablero);

        if (disponibles.Count == 0)
            return;

        int mejorColumna = disponibles[0];
        float mejorScore = -9999;

        // Evaluar columnas
        foreach (int col in disponibles)
        {
            float victorias = 0;

            for (int i = 0; i < simulacionesPorMovimiento; i++)
            {
                int[,] copia = CopiarTablero(tablero);

                int fila = ObtenerFilaDisponible(copia, col);

                copia[fila, col] = 2;

                float resultado = SimularPartida(copia, 1);

                victorias += resultado;
            }

            float score = victorias / simulacionesPorMovimiento;

            Debug.Log("Columna " + col + " Score: " + score);

            if (score > mejorScore)
            {
                mejorScore = score;
                mejorColumna = col;
            }
        }

        ColocarFicha(mejorColumna, 2);

        turnoJugador = true;
    }

    // ==================================================
    // SIMULAR PARTIDA
    // ==================================================
    float SimularPartida(int[,] estado, int turno)
    {
        while (true)
        {
            List<int> disponibles = ObtenerColumnasDisponibles(estado);

            // Empate
            if (disponibles.Count == 0)
                return 0.5f;

            int col = disponibles[Random.Range(0, disponibles.Count)];

            int fila = ObtenerFilaDisponible(estado, col);

            estado[fila, col] = turno;

            // Victoria
            if (VerificarVictoria(estado, fila, col, turno))
            {
                if (turno == 2)
                    return 1f;
                else
                    return 0f;
            }

            // Cambiar turno
            turno = (turno == 1) ? 2 : 1;
        }
    }

    // ==================================================
    // COPIAR TABLERO
    // ==================================================
    int[,] CopiarTablero(int[,] original)
    {
        int[,] copia = new int[filas, columnasCantidad];

        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < columnasCantidad; c++)
            {
                copia[f, c] = original[f, c];
            }
        }

        return copia;
    }

    // ==================================================
    // COLUMNAS DISPONIBLES
    // ==================================================
    List<int> ObtenerColumnasDisponibles(int[,] estado)
    {
        List<int> lista = new List<int>();

        for (int c = 0; c < columnasCantidad; c++)
        {
            if (estado[filas - 1, c] == 0)
                lista.Add(c);
        }

        return lista;
    }

    // ==================================================
    // FILA DISPONIBLE
    // ==================================================
    int ObtenerFilaDisponible(int[,] estado, int columna)
    {
        for (int f = 0; f < filas; f++)
        {
            if (estado[f, columna] == 0)
                return f;
        }

        return -1;
    }

    // ==================================================
    // TABLERO LLENO
    // ==================================================
    bool TableroLleno(int[,] estado)
    {
        for (int c = 0; c < columnasCantidad; c++)
        {
            if (estado[filas - 1, c] == 0)
                return false;
        }

        return true;
    }

    // ==================================================
    // VERIFICAR VICTORIA
    // Horizontal, vertical y diagonales
    // ==================================================
    bool VerificarVictoria(int[,] estado, int fila, int columna, int jugador)
    {
        // Horizontal
        if (
            Contar(estado, fila, columna, 1, 0, jugador) +
            Contar(estado, fila, columna, -1, 0, jugador) >= 3
        )
            return true;

        // Vertical
        if (
            Contar(estado, fila, columna, 0, 1, jugador) +
            Contar(estado, fila, columna, 0, -1, jugador) >= 3
        )
            return true;

        // Diagonal \
        if (
            Contar(estado, fila, columna, 1, 1, jugador) +
            Contar(estado, fila, columna, -1, -1, jugador) >= 3
        )
            return true;

        // Diagonal /
        if (
            Contar(estado, fila, columna, 1, -1, jugador) +
            Contar(estado, fila, columna, -1, 1, jugador) >= 3
        )
            return true;

        return false;
    }

    // ==================================================
    // CONTAR FICHAS
    // ==================================================
    int Contar(int[,] estado, int fila, int columna, int dx, int dy, int jugador)
    {
        int count = 0;

        int f = fila + dy;
        int c = columna + dx;

        while (
            f >= 0 &&
            f < filas &&
            c >= 0 &&
            c < columnasCantidad &&
            estado[f, c] == jugador
        )
        {
            count++;

            f += dy;
            c += dx;
        }

        return count;
    }
}
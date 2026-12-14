using System.Collections.Generic;
using UnityEngine;

public class SCR_MG77_Piezas
{
    public static readonly Dictionary<string, Vector2Int[]> Piezas = new Dictionary<string, Vector2Int[]>
    {
        {"PT1", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(0,-1)

        }},

        //REVISAR TODAS LAS COORDENADAS y PORQUE ES + HACIA ABAJO Y - HACIA ARRIBA (xd)

        {"PT2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(0,1),
            new Vector2Int(0,-1)

        }},

        {"PL1", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(0,1),
            new Vector2Int(0,-1),
            new Vector2Int(-1,1)

        }},

        {"PJ1", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(-1,1)

        }},

        {"PI", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(0,1),
            new Vector2Int(0,2),
            new Vector2Int(0,-1)

        }},

        {"PL2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(-1,-1)

        }},

        {"PO", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(1,1),
            new Vector2Int(0,1)

        }},

        {"PS1", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(-1,0),
            new Vector2Int(0,1),
            new Vector2Int(1,1)

        }},

        {"PS2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(0,1),
            new Vector2Int(1,-1)

        }},

        {"PJ2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(0,-1),
            new Vector2Int(1,1)

        }},
    };
}

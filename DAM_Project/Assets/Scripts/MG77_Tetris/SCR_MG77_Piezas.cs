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

        {"PT2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(0,-1),
            new Vector2Int(0,1)

        }},

        {"PL1", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(0,-1),
            new Vector2Int(0,1),
            new Vector2Int(-1,-1)

        }},

        {"PJ1", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(-1,-1)

        }},

        {"PI", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(0,-1),
            new Vector2Int(0,-2),
            new Vector2Int(0,1)

        }},

        {"PL2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(-1,1)

        }},

        {"PO", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(1,-1),
            new Vector2Int(0,-1)

        }},

        {"PS1", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(-1,0),
            new Vector2Int(0,-1),
            new Vector2Int(1,-1)

        }},

        {"PS2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(0,-1),
            new Vector2Int(1,1)

        }},

        {"PJ2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,-1),
            new Vector2Int(0,-1),
            new Vector2Int(0,1)

        }},

        {"PT4", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(0,1)

        }},

        {"PT3", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(0,-1),
            new Vector2Int(0,1),
            new Vector2Int(-1,0)

        }},

        {"PL3", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(0,-1),
            new Vector2Int(0,-2),
            new Vector2Int(1,0)

        }},

        {"PL4", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(1,-1)

        }},

        {"PJ3", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(0,-1),
            new Vector2Int(0,-2),
            new Vector2Int(-1,0)

        }},

        {"PJ4", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(1,1)

        }},

        {"PI2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(2,0),
            new Vector2Int(-1,0)

        }},

        {"PZ1", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(0,-1),
            new Vector2Int(-1,-1)

        }},

        {"PZ2", new Vector2Int[] {
            new Vector2Int(0,0),
            new Vector2Int(1,0),
            new Vector2Int(0,1),
            new Vector2Int(1,-1)

        }},
    };
}

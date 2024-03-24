using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public GameObject Lamb;

    private GameObject[,] positions = new GameObject[8, 8];
    private GameObject[] playerLamb = new GameObject[15];
    private GameObject[] playerWolf = new GameObject[3];

    private string currentPlayer = "lambs";

    private bool gameOver = false;

    // Start is called before the first frame update
    void Start()
    {
        playerLamb = new GameObject[] {
            Create("lamb_1", 0, 0), Create("lamb_2", 0, 0), Create("lamb_3", 0, 0), 
            Create("lamb_4", 0, 0), Create("lamb_5", 0, 0), Create("lamb_6", 0, 0), 
            Create("lamb_7", 0, 0), Create("lamb_8", 0, 0), Create("lamb_9", 0, 0), 
            Create("lamb_10", 0, 0), Create("lamb_11", 0, 0), Create("lamb_12", 0, 0), 
            Create("lamb_13", 0, 0), Create("lamb_14", 0, 0), Create("lamb_15", 0, 0)
        };
        playerWolf = new GameObject[] {
            Create("wolf_1", 0, 0), Create("wolf_2", 0, 0), Create("wolf_3", 0, 0)
        };

        for (int i = 0; i < playerWolf.Length; i++){
            SetPosition(playerWolf[i]);
            SetPosition(playerLamb[i]);
        }
    }

    public GameObject Create(string name, int x, int y){
        GameObject obj = Instantiate(Lamb, new Vector3(0,0,-1), Quaternion.identity);
        Pieces cm = obj.GetComponent<Pieces>();
        cm.name = name;
        cm.SetXBoard(x);
        cm.SetYBoard(y);
        cm.Activate();
        return obj;
    }

    public void SetPosition(GameObject obj){
        Pieces cm = obj.GetComponent<Pieces>();

        positions[cm.GetXBoard(),cm.GetYBoard()] = obj;
    }
}

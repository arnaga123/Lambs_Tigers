using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pieces : MonoBehaviour
{
    public GameObject controller;
    public GameObject movePlate;

    private int xBoard = -1;
    private int yBoard = -1;

    private string player;

    public Sprite lamb_1, lamb_2, lamb_3, lamb_4, lamb_5, lamb_6, lamb_7, lamb_8, lamb_9, lamb_10, lamb_11, lamb_12, lamb_13, lamb_14, lamb_15;
    public Sprite wolf_1, wolf_2, wolf_3;

    public void Activate()
    {
        controller = GameObject.FindGameObjectWithTag("GameController");

        SetCoords();

        switch (this.name)
        {
            case "lamb_1": this.GetComponent<SpriteRenderer>().sprite = lamb_1; break;
            case "lamb_2": this.GetComponent<SpriteRenderer>().sprite = lamb_2; break;
            case "lamb_3": this.GetComponent<SpriteRenderer>().sprite = lamb_3; break;
            case "lamb_4": this.GetComponent<SpriteRenderer>().sprite = lamb_4; break;
            case "lamb_5": this.GetComponent<SpriteRenderer>().sprite = lamb_5; break;
            case "lamb_6": this.GetComponent<SpriteRenderer>().sprite = lamb_6; break;
            case "lamb_7": this.GetComponent<SpriteRenderer>().sprite = lamb_7; break;
            case "lamb_8": this.GetComponent<SpriteRenderer>().sprite = lamb_8; break;
            case "lamb_9": this.GetComponent<SpriteRenderer>().sprite = lamb_9; break;
            case "lamb_10": this.GetComponent<SpriteRenderer>().sprite = lamb_10; break;
            case "lamb_11": this.GetComponent<SpriteRenderer>().sprite = lamb_11; break;
            case "lamb_12": this.GetComponent<SpriteRenderer>().sprite = lamb_12; break;
            case "lamb_13": this.GetComponent<SpriteRenderer>().sprite = lamb_13; break;
            case "lamb_14": this.GetComponent<SpriteRenderer>().sprite = lamb_14; break;
            case "lamb_15": this.GetComponent<SpriteRenderer>().sprite = lamb_15; break;

            case "wolf_1": this.GetComponent<SpriteRenderer>().sprite = wolf_1; break;
            case "wolf_2": this.GetComponent<SpriteRenderer>().sprite = wolf_2; break;
            case "wolf_3": this.GetComponent<SpriteRenderer>().sprite = wolf_3; break;
        }
    }

    public void SetCoords() {
        float x = xBoard;
        float y = yBoard;

        x *= 0.66f;
        y *= 0.66f;

        x += -2.3f;
        y += -2.3f;

        this.transform.position = new Vector3(x,y,-1.0f);
    }

    public int GetXBoard()
    {
        return xBoard;
    }

    public int GetYBoard()
    {
        return yBoard;
    }

    public void SetXBoard(int x)
    {
        xBoard = x;
    }

    public void SetYBoard(int y)
    {
        yBoard = y;
    }
}


using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class simonSays : BasePuzzle
{
    public int width = 7;
    public int height = 7;
    public float tileSize = 0.42f;
    public int ile_kolorow = 5;

    public GameObject button;

    public Dictionary<int, GameObject> colors = new Dictionary<int, GameObject>();
    public GameObject button_main;
    System.Random rnd = new System.Random();
    public List<int> puzzle_order= new List<int>();
    public List<int> player_order = new List<int>();
    public List<GameObject> nodes= new List<GameObject>();
    public int current_lvl;
    public GameObject node;
    public int order_length=3;
    public bool simon_says_buffer = false; //czeka az sie wykona pokazanie sekwencji srodkowego buttona 
    public bool player_choosing = false; //czeka az gracz wi




    void Start()
    {
        GeneratePuzzle();
       
    }

    public void GeneratePuzzle()
    {
ApplyDifficultySettings();
        //order_length = 5;
        //ile_kolorow = 5;
        BuildButtons(ile_kolorow);
    }

   
private void ApplyDifficultySettings()
{
    if (GameSessionConfig.Instance == null)
        return;

    switch (GameSessionConfig.Instance.currentDifficulty)
    {
        case GameDifficulty.Easy:
            break;

        case GameDifficulty.Normal:
             ile_kolorow = 5;
             order_length = 4;
            break;

        case GameDifficulty.Hard:
             ile_kolorow = 7;
             order_length = 6;
            break;
    }
}

    //works
    void BuildButtons(int x)
    {
        
        colors.Clear();
        float angle= 360 / x;
        Vector3 box_size = get_box_size();
        
        Vector3 pos = transform.position+new Vector3(0f,0f,-0.25f);
        if (button)
        {
            for (int i = -1; i < x; i++)
            {
                GameObject click_button = Instantiate(button, pos, Quaternion.identity, this.transform);
                colors[i] = click_button;
                if (click_button.GetComponent<SimonSays_btn>())
                {
                    if (colors[i] != null)
                    {
                        SimonSays_btn btn=click_button.GetComponent<SimonSays_btn>();
                        if (btn != null)
                        {
                            if (i != -1)
                            {
                                btn.set_radius_angle(0.8f, i * angle, Color.HSVToRGB((float)(i) / (float)(x), 1f, 1f), i,this);
                                button_main = click_button;
                            }
                            else
                            {
                                btn.set_radius_angle(0, 0, UnityEngine.Color.gray, i,this);
                            }
                            //btn.transform.localScale= new Vector3(transform.localScale);
                        }
                        else { Debug.Log("cant find simonSays_btn"); }
                    }
                    else { Debug.Log("no color"); }
                }
            }
        }
        else { Debug.Log("error button"); }
        puzzle_reset();

        if (node)
        {
            float offset = 0.25f;
            pos += new Vector3(-(offset) *order_length/2, box_size.y / 2, 0f);
            
            for(int i = 0; i < order_length; i++)
            {
                
                GameObject node_temp = Instantiate(node, pos, Quaternion.identity, this.transform);
                Vector3 temp = node_temp.transform.localScale;
                node_temp.transform.Rotate(90, 0, 0);
                node_temp.transform.localScale = new Vector3(0.12f / transform.lossyScale.x, 0.12f/transform.lossyScale.z, 0.12f / transform.lossyScale.y);
                pos += new Vector3(offset, 0f, 0f);
                nodes.Add( node_temp);
                node_color(Color.red, i);

            }
        }
        else { Debug.Log("error node"); }

    }

    ///works
    private Vector3 get_box_size()
    {        
        if (GetComponentInParent<Collider>())
        {
            return GetComponentInParent<Collider>().bounds.size;
        }
        Debug.Log("nie mozna znalezc collider'a puzzle box'a");
        return Vector3.zero;
    }
    public  bool CheckWinCondition()
    {
        if (check_correct_order())
        {
           
            if (player_order.Count == puzzle_order.Count)
            {
                //Debug.Log("win!");
                simon_says_buffer = true;
                OnPuzzleSolved();
                
                return true;
            }
            else { 
                //Debug.Log("So far so good!");
                
                }
            
        }
        else if (player_order.Count == 0 )
        {
            player_choosing = false;
            blink_hints();
            
        }
        else
        {
            puzzle_reset();
            
        }
        if (player_order.Count >= current_lvl)
        {
            
            player_order.Clear();
            player_choosing = false;
            current_lvl++;
            colors[-1].GetComponent<SimonSays_btn>().my_text.text = "GO";
            //Debug.Log("next level! " + current_lvl);

        }
        return false;
    }

    //works
    public List<UnityEngine.Color> blink_hints()
    {

        int current = current_lvl;
        List<UnityEngine.Color> temp = new List<UnityEngine.Color>();
        if (current <= puzzle_order.Count)
        {
            for (int j = 0; j < current; j++)
            {
                temp.Add(colors[puzzle_order[j]].GetComponent<SimonSays_btn>().myColor);

            }
        }
        //colors[-1].GetComponent<SimonSays_btn>().color_waiter_main(temp);
        //Debug.Log("hints, " + temp.Count);
        return temp;
        
    }
    
    public bool check_correct_order()
    {
        int current = player_order.Count;

        if (current-1 >= 0 && player_order.Count<= puzzle_order.Count)
        {
            for (int i = 0; i < current; i++)
            {
                if(player_order[i] != puzzle_order[i])
                {
                    //Debug.Log("Whoops... try again!");
                    return false;
                }
                node_color(Color.green, current - 1);
            }
        }
        else if(player_order.Count > puzzle_order.Count)
        {
            Debug.Log("player list too long");
        }
        else { //Debug.Log("order lists are empty"); 
            return false; }


        
        return true;

    }
    public void puzzle_reset()
    {
        //Debug.Log("------reset-----");
        player_order.Clear();
        puzzle_order = new_color_order(order_length);
        
        foreach (int i in colors.Keys)
        {
           
            colors[i].GetComponent<SimonSays_btn>().reset_flicker();
            if (i == -1)
            {
                colors[i].GetComponent<SimonSays_btn>().my_text.text = "GO";
            }
            
        }
        for(int i=0;i<nodes.Count;i++)
        {
            node_color(Color.red, i);
        }
        blink_hints();
        player_choosing = false;
        simon_says_buffer = false;
        current_lvl = 1;
        

    }

    
    private void node_color(Color color, int i)
    {
        if (i < nodes.Count)
        {
            if (nodes[i].GetComponent<Renderer>())
            {
                nodes[i].GetComponent<Renderer>().material.color = color;
            }
            else { Debug.Log("node has no renderer"); }
        }
        
    }

    //works
    public List<int> new_color_order(int amount)
    {
        List<int> temp= new List<int>();
        string str = "";
        int rand = 0;

        for (int i = 0; i < amount; i++)
        {
            rand = rnd.Next(ile_kolorow );
            str += " "+ rand;
            temp.Add(rand);
        }
        return temp;

    }

}
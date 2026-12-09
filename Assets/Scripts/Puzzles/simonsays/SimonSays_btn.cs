using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class SimonSays_btn : MonoBehaviour
{
    public GameObject button;
    public int button_id;
    public UnityEngine.Color myColor;
    public simonSays parent_script;
    public TextMeshPro my_text;
    public void set_radius_angle(float radius,float angle,UnityEngine.Color color,int id, simonSays script)
    {
        myColor = color;
        button_id = id;
        if (button_id != -1)
        {
            my_text.enabled = false;
        }
        button.transform.localPosition = new Vector3(radius, 0, 0);
        transform.Rotate(0.0f,0.0f, angle,Space.Self);
        //Debug.Log("rotated by "+angle+" radius of "+radius);
        parent_script = script;

        Renderer color_temp=button.GetComponent<Renderer>();
        if (color_temp != null)
        {
            color_temp.material.color= color;
        }
        else Debug.Log("no material ");
    }
    public void click_button()
    {
        // Debug.Log("this button id " + button_id);
        if (!parent_script.simon_says_buffer)
        {
            if (button_id != -1)
            {
                if (parent_script.player_choosing)
                {
                    StartCoroutine(color_waiter(new UnityEngine.Color(100, 100, 100)));
                    if (parent_script)
                    {
                        parent_script.player_order.Add(button_id);
                        //Debug.Log("player list: " + print_list(parent_script.player_order) + "\npuzzle list: " + print_list(parent_script.puzzle_order));
                    }
                    

                }

            }
            else if (parent_script && !parent_script.player_choosing)
            {


                parent_script.blink_hints();
                StartCoroutine(color_waiter_main(parent_script.blink_hints()));



            }
            else
            {//Debug.Log("Doing nothin " + parent_script.player_choosing);
            }
            parent_script.CheckWinCondition();
            //color_temp.material.color = color;

        }
    }
    public string print_list(List<int> list)
    {
        string str = "";
        foreach(int i in list)
        {
            str += ", "+i;
        }
        return str;
    }

    
    public IEnumerator color_waiter(UnityEngine.Color flicker)
    {
        
        
            Renderer color = button.GetComponent<Renderer>();
            UnityEngine.Color color_temp = color.material.color;
            button.GetComponent<Renderer>().material.color = new UnityEngine.Color(100, 100, 100);
            yield return new WaitForSecondsRealtime(0.5f);

            button.GetComponent<Renderer>().material.color = myColor;
        
        
    }
    

    public void reset_flicker()
    {
        StartCoroutine(color_waiter(new UnityEngine.Color(0,0,0)));
    }
    

    //works
    public IEnumerator color_waiter_main(List<UnityEngine.Color> colors)
    {

        parent_script.simon_says_buffer = true;
        my_text.text = "3";
        yield return new WaitForSecondsRealtime(0.5f);
        my_text.text = "2";
        yield return new WaitForSecondsRealtime(0.5f);
        my_text.text = "1";
        yield return new WaitForSecondsRealtime(0.5f);
        my_text.text = "";
        Renderer color = button.GetComponent<Renderer>();
        yield return new WaitForSecondsRealtime(0.5f);
        foreach (UnityEngine.Color col in colors) {
            button.GetComponent<Renderer>().material.color = col;
            yield return new WaitForSecondsRealtime(0.5f);
            button.GetComponent<Renderer>().material.color = new UnityEngine.Color(100,100, 100);
            yield return new WaitForSecondsRealtime(0.5f);
        }

        button.GetComponent<Renderer>().material.color = new UnityEngine.Color(100,100,100);
        parent_script.simon_says_buffer=false;
        parent_script.player_choosing = true;
    }


}

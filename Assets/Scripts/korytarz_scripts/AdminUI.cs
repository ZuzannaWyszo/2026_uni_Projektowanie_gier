using TMPro;
using UnityEngine;

public class AdminUI : MonoBehaviour
{
    public TextMeshProUGUI admin_text;
    public void change_admin_text(bool admin)
    {
        if (admin_text){
            if (admin) { admin_text.text = "ctrl + click dla AdminView"; }
            else admin_text.text = "x - nowy korytarz \nz - exit admin view";
        }
        else { Debug.Log("cant find the text helper"); }
        
    }
}

using UnityEngine;

public class checkpoint : MonoBehaviour
{
    public korytarzInstantiate moj_korytarz;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(moj_korytarz ==null) { Debug.Log("skrypt korytarza potrzebny "); }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

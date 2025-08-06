using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ArrowCount : MonoBehaviour
{
    private TextMeshProUGUI text;
    private PlayerCombat playerCombat;
    
    // Start is called before the first frame update
    void Start()
    {
        text = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        playerCombat = GameObject.Find("Player").GetComponent<PlayerCombat>();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = "X " + playerCombat.arrowCurrent;
    }
}

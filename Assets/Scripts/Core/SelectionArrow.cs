using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectionArrow : MonoBehaviour
{
    private RectTransform rect;
    [SerializeField] private RectTransform[] options;
    [SerializeField] private AudioClip changeSound;
    [SerializeField] private AudioClip interactSound;

    private int currentPos;

    private void Awake(){
        rect = GetComponent<RectTransform>();
    }

    private void Update() {

        if ( Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) ) 
            ChangePos(-1);

        if ( Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) )
            ChangePos(1);

        if ( Input.GetKeyDown(KeyCode.Return))
            Interact();
        
    }

    private void ChangePos(int _change) {
        currentPos +=  _change;

        if ( _change != 0 )
            SoundManager.instance.PlaySound(changeSound);

        if ( currentPos < 0 )
            currentPos = options.Length -1;
        if ( currentPos > options.Length -1 )
            currentPos = 0;
        

        rect.position = new Vector3(options[currentPos].position.x - options[currentPos].sizeDelta.x / 2 , options[currentPos].position.y, 0);
    }

    private void Interact() {
        SoundManager.instance.PlaySound(interactSound);
        options[currentPos].GetComponent<Button>().onClick.Invoke();
    }
}

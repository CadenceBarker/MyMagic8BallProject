using UnityEngine;
using TMPro;

public class Magic8Ball : MonoBehaviour
{
    private string[] answers = { "Yes", "No", "Ask again later", "Don't count on it", "Very doubtful", "Better not to tell you now", "Most likely", "It is certain", "Signs point to yes"  };
    public TextMeshProUGUI answerText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            int index = Random.Range(0, answers.Length);
            answerText.text = answers[index]; 
        }
    }
}

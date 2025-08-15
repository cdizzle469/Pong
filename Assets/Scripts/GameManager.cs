using TMPro;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    [Header("Ball")]
    public GameObject ball;

    [Header("Player 1")]
    public GameObject player1Paddle;
    public GameObject player1Goal;

    [Header("Player 2")]
    public GameObject player2Paddle;
    public GameObject player2Goal;

    [Header("Score UI")]
    public GameObject player1Text;
    public GameObject player2Text;

    private int player2score;
    private int player1score;

    public void Player1Scored()
    {
        player1score++;
        player1Text.GetComponent<TextMeshProUGUI>().text = player1score.ToString();
        ResetPosition();
    }
    public void Player2Scored()
    {
        player2score++;
        player2Text.GetComponent<TextMeshProUGUI>().text = player2score.ToString();
        ResetPosition();
    }
    private void ResetPosition()
    {
        Debug.Log($"Player score is: {player2score}");
        ball.GetComponent<ball>().reset();


    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
       
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

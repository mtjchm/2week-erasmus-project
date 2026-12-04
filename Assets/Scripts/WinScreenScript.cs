using System;
using UnityEngine;

public class WinScreenScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private TMPro.TextMeshProUGUI winText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        winText.SetText($"Level complete\\nScore: {GameManager.score}\\nTime bonus: {GameManager.winBonus}\\nTotal: {GameManager.Score}");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Goal : MonoBehaviour
{
    [SerializeField] bool isPlayer2;
    [SerializeField] ParticleSystem confetti;

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.tag == "Ball") GameManager.Instance.Score(isPlayer2);
        confetti.Play();
    }

    private void Update() {
        bool isMainMenuActive = GameManager.Instance.activeMenu == GameManager.Menu.Main;

        if (isMainMenuActive || GameManager.Instance.isNewGame) confetti.Clear();
    }
}

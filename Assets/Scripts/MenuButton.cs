using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour
{
    [SerializeField] private GameManager.Menu targetMenu;
    private Button button;

    private void Start() {
        button = gameObject.GetComponent<Button>();
        button.onClick.AddListener(() => GameManager.Instance.UpdateMenu(targetMenu));
    }
}

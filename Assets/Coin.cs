using UnityEngine;
using UnityEngine;
using UnityEngine.UI;

public class Coins : MonoBehaviour
{
    [SerializeField] private int _coins;

    [SerializeField] private Text _coinsText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Coins")
        {
            _coins++;
            _coinsText.text = _coins.ToString();
            Destroy(other.gameObject);
        }
    }
}

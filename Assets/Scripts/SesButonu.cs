using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SesButonu : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(Degistir);
        YaziyiGuncelle();
    }

    void Degistir()
    {
        int yeni = PlayerPrefs.GetInt("SesAcik", 1) == 1 ? 0 : 1;
        PlayerPrefs.SetInt("SesAcik", yeni);
        PlayerPrefs.Save();
        AudioListener.volume = yeni;
        YaziyiGuncelle();
    }

    void YaziyiGuncelle()
    {
        bool acik = PlayerPrefs.GetInt("SesAcik", 1) == 1;
        GetComponentInChildren<TMP_Text>().text = acik ? "Ses: Açýk" : "Ses: Kapalý";
    }
}
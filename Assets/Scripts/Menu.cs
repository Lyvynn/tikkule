using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public GameObject anaPanel;
    public GameObject seviyePaneli;
    public Button[] seviyeButonlari;
    public Image[] rozetResimleri;
    public TMP_Text skorTablosu;

    string[] rozetler = { "Ýlk Kule", "5 Kusursuz", "Þehrin Mimarý" };

    void Start()
    {
        AnaPaneliAc();
        skorTablosu.text = Kayit.SkorMetni();

        int acikSeviye = PlayerPrefs.GetInt("AcikSeviye", 1);
        for (int i = 0; i < seviyeButonlari.Length; i++)
            seviyeButonlari[i].interactable = i + 1 <= acikSeviye;

        for (int i = 0; i < rozetResimleri.Length; i++)
        {
            bool kazanildi = PlayerPrefs.GetInt(rozetler[i], 0) == 1;
            rozetResimleri[i].color = kazanildi ? Color.white : new Color(0.2f, 0.2f, 0.2f);
        }
    }

    public void AnaPaneliAc()
    {
        anaPanel.SetActive(true);
        seviyePaneli.SetActive(false);
    }

    public void SeviyePaneliniAc()
    {
        anaPanel.SetActive(false);
        seviyePaneli.SetActive(true);
    }

    public void SeviyeBaslat(int no)
    {
        SceneManager.LoadScene("Seviye" + no);
    }

    public void Cikis()
    {
        Application.Quit();
    }
}
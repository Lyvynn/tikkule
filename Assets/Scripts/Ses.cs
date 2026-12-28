using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ses : MonoBehaviour
{
    static Ses ornek;

    public AudioSource efektKaynagi;
    public AudioClip buton;
    public AudioClip puan;
    public AudioClip iska;
    public AudioClip rozet;
    public AudioClip seviye;

    void Awake()
    {
        // Menüye dönünce ikinci bir müzik baþlamasýn
        if (ornek != null)
        {
            Destroy(gameObject);
            return;
        }
        ornek = this;
        DontDestroyOnLoad(gameObject);
        AudioListener.volume = PlayerPrefs.GetInt("SesAcik", 1);
        SceneManager.sceneLoaded += ButonlariBagla;
    }

    // Açýlan sahnedeki bütün butonlara týk sesi ekler
    void ButonlariBagla(Scene sahne, LoadSceneMode mod)
    {
        foreach (GameObject nesne in sahne.GetRootGameObjects())
            foreach (Button b in nesne.GetComponentsInChildren<Button>(true))
                b.onClick.AddListener(() => Cal("buton"));
    }

    public static void Cal(string ad)
    {
        if (ornek == null) return;

        AudioClip klip = null;
        if (ad == "buton") klip = ornek.buton;
        else if (ad == "puan") klip = ornek.puan;
        else if (ad == "iska") klip = ornek.iska;
        else if (ad == "rozet") klip = ornek.rozet;
        else if (ad == "seviye") klip = ornek.seviye;

        if (klip != null) ornek.efektKaynagi.PlayOneShot(klip);
    }
}
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class Seviye
{
    public int hedefKat;
    public float hiz;
    public float genislik;
    public float ruzgar;
}

public class Kule : MonoBehaviour
{
    [Header("Oyun")]
    public int seviyeNo = 1;
    public Parca parcaPrefab;
    public Sprite[] parcaResimleri;
    public Transform tepe;
    public int puan = 0;
    public int can = 3;
    public Seviye[] seviyeler;

    [Header("Ekran yazýlarý")]
    public TMP_Text puanYazisi;
    public TMP_Text canYazisi;
    public TMP_Text katYazisi;
    public TMP_Text bilgiYazisi;

    [Header("Sonuç paneli")]
    public GameObject sonucPaneli;
    public TMP_Text sonucYazisi;
    public TMP_Text skorTablosu;
    public TMP_InputField adKutusu;
    public Button kaydetButonu;

    [Header("Duraklatma")]
    public GameObject duraklatPaneli;

    Parca aktif;
    Seviye ayar;
    string sonrakiSahne;
    string yeniRozetler = "";
    int kat = 0;
    int ustUste = 0;
    int sonResim = -1;

    void Start()
    {
        Time.timeScale = 1;
        sonucPaneli.SetActive(false);
        duraklatPaneli.SetActive(false);
        sonrakiSahne = "Seviye" + seviyeNo;
        ayar = seviyeler[seviyeNo - 1];
        bilgiYazisi.text = "Seviye " + seviyeNo;
        YazilariGuncelle();
        YeniParca();
    }

    void Update()
    {
        if (aktif == null || Time.timeScale == 0) return;

        if (Input.GetKeyDown(KeyCode.Space))
            aktif.dusuyor = true;

        if (aktif.dusuyor && aktif.transform.position.y <= tepe.position.y + 1f)
            ParcaIndi();
    }

    void LateUpdate()
    {
        Camera.main.transform.position = new Vector3(tepe.position.x, tepe.position.y + 3.5f, -10);
    }

    void YeniParca()
    {
        Vector3 konum = new Vector3(tepe.position.x, tepe.position.y + 6f, 0);
        aktif = Instantiate(parcaPrefab, konum, Quaternion.identity);
        aktif.merkezX = tepe.position.x;
        aktif.hiz = ayar.hiz;
        aktif.genislik = ayar.genislik;
        aktif.ruzgar = ayar.ruzgar;
        ResimSec();
    }

    // Rastgele parça resmi seçer, ayný renk arka arkaya gelmez
    void ResimSec()
    {
        SpriteRenderer resim = aktif.GetComponent<SpriteRenderer>();
        resim.sortingOrder = kat + 1;

        if (parcaResimleri.Length == 0) return;

        int no = Random.Range(0, parcaResimleri.Length);
        if (no == sonResim) no = (no + 1) % parcaResimleri.Length;
        sonResim = no;
        resim.sprite = parcaResimleri[no];
    }

    void ParcaIndi()
    {
        float kayma = Mathf.Abs(aktif.transform.position.x - tepe.position.x);

        if (kayma > 1.25f)
        {
            can--;
            ustUste = 0;
            bilgiYazisi.text = "Iska!";
            Ses.Cal("iska");
            Destroy(aktif.gameObject);
        }
        else
        {
            bool kusursuz = kayma < 0.2f;
            puan += kusursuz ? 25 : 10;
            bilgiYazisi.text = kusursuz ? "Kusursuz!" : "Güzel!";
            Ses.Cal("puan");
            aktif.transform.position = new Vector3(aktif.transform.position.x, tepe.position.y + 1f, 0);
            aktif.enabled = false;
            tepe = aktif.transform;
            kat++;

            if (kusursuz) ustUste++;
            else ustUste = 0;
            if (ustUste == 5) RozetKazan("5 Kusursuz");
        }

        aktif = null;
        YazilariGuncelle();

        if (kat >= ayar.hedefKat) SeviyeBitti();
        else if (can <= 0) OyunBitti();
        else YeniParca();
    }

    void SeviyeBitti()
    {
        Ses.Cal("seviye");
        RozetKazan("Ýlk Kule");

        if (seviyeNo < seviyeler.Length)
        {
            sonrakiSahne = "Seviye" + (seviyeNo + 1);

            // Sonraki seviyenin kilidini aç
            int acik = PlayerPrefs.GetInt("AcikSeviye", 1);
            PlayerPrefs.SetInt("AcikSeviye", Mathf.Max(acik, seviyeNo + 1));
            PlayerPrefs.Save();

            SonucuGoster("Seviye tamam!");
        }
        else
        {
            RozetKazan("Þehrin Mimarý");
            sonrakiSahne = "Seviye1";
            SonucuGoster("Tüm kuleler tamam!");
        }
    }

    void OyunBitti()
    {
        SonucuGoster("Kule yýkýldý!");
    }

    void RozetKazan(string rozet)
    {
        if (Kayit.RozetVer(rozet))
        {
            yeniRozetler += "\nYeni rozet: " + rozet;
            Ses.Cal("rozet");
        }
    }

    void SonucuGoster(string baslik)
    {
        bilgiYazisi.text = "";
        sonucYazisi.text = baslik + "\nPuan: " + puan + yeniRozetler;
        skorTablosu.text = Kayit.SkorMetni();
        sonucPaneli.SetActive(true);
    }

    // Sonuç paneli: Kaydet butonu
    public void SkoruKaydet()
    {
        string ad = adKutusu.text == "" ? "Oyuncu" : adKutusu.text;
        Kayit.SkorEkle(ad, puan);
        skorTablosu.text = Kayit.SkorMetni();
        kaydetButonu.interactable = false;
    }

    // Sonuç paneli: Devam butonu
    public void DevamEt()
    {
        SceneManager.LoadScene(sonrakiSahne);
    }

    // Oyun ekraný: Duraklat butonu
    public void Duraklat()
    {
        if (aktif == null) return;
        Time.timeScale = 0;
        duraklatPaneli.SetActive(true);
    }

    // Duraklatma paneli: Devam butonu
    public void OyunaDon()
    {
        Time.timeScale = 1;
        duraklatPaneli.SetActive(false);
        // Boþluk tuþu son basýlan butona tekrar basmasýn
        EventSystem.current.SetSelectedGameObject(null);
    }

    // Bütün Ana Menü butonlarý
    public void AnaMenuyeDon()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("AnaMenu");
    }

    void YazilariGuncelle()
    {
        puanYazisi.text = "Puan: " + puan;
        canYazisi.text = "Can: " + can;
        katYazisi.text = "Kat: " + kat + "/" + ayar.hedefKat;
    }
}
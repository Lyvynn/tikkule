using UnityEngine;

public static class Kayit
{
    // Rozet ilk kez kazanıldıysa true döner
    public static bool RozetVer(string rozet)
    {
        if (PlayerPrefs.GetInt(rozet, 0) == 1) return false;
        PlayerPrefs.SetInt(rozet, 1);
        PlayerPrefs.Save();
        return true;
    }

    // Skoru doğru sıraya koyar, alttakileri kaydırır
    public static void SkorEkle(string ad, int puan)
    {
        bool girdi = false;
        for (int i = 0; i < 5; i++)
        {
            int eskiPuan = PlayerPrefs.GetInt("Skor" + i, 0);
            string eskiAd = PlayerPrefs.GetString("Ad" + i, "---");

            if (girdi || puan > eskiPuan)
            {
                PlayerPrefs.SetInt("Skor" + i, puan);
                PlayerPrefs.SetString("Ad" + i, ad);
                puan = eskiPuan;
                ad = eskiAd;
                girdi = true;
            }
        }
        PlayerPrefs.Save();
    }

    // Skor tablosunun yazısı
    public static string SkorMetni()
    {
        string metin = "<align=center>EN İYİ 5</align>\n\n";
        for (int i = 0; i < 5; i++)
        {
            string ad = PlayerPrefs.GetString("Ad" + i, "---");
            int puan = PlayerPrefs.GetInt("Skor" + i, 0);
            metin += (i + 1) + ". " + ad + "<pos=75%>" + puan + "\n";
        }
        return metin;
    }
}
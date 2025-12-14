using UnityEngine;
using UnityEngine.UIElements;

public class DungeonDoor : MonoBehaviour
{

    public GameObject sonrakiOdaDugmesi;
    public GameObject kapýKilitliIconu;

    private bool oyuncuKapiEtkilesimi = false;

    private void Start()
    {
        sonrakiOdaDugmesi.SetActive(false);
        kapýKilitliIconu.SetActive(false);
    }

    private void Update()
    {
        if(oyuncuKapiEtkilesimi && Input.GetKeyDown(KeyCode.E))
        {
            sonrakiOdaDugmesi.SetActive(false);
            if (kapiTipi == KapiTipi.ToCorridor)
            {
                Debug.Log("Koridora geçiliyor...");
                DungeonManager.Instance.GoToCorridor();
                oyuncuKapiEtkilesimi = false;
            }
            else if (kapiTipi == KapiTipi.ToNextRoom)
            {
                Debug.Log("Sonraki odaya geçiliyor...");
                DungeonManager.Instance.GoToNextRoom();
                oyuncuKapiEtkilesimi = false;
            }
        }
    }

    public enum KapiTipi
    {
        ToCorridor, // Zindan odasýndan koridora giden kapý
        ToNextRoom  // Koridordan bir sonraki odaya/bossa giden kapý
    }

    public KapiTipi kapiTipi;
    public bool kilitliMi = true; // Düþmanlar ölünce bunu false yapacaz

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sadece oyuncu çarparsa ve kapý kilitli deðilse
        if (other.CompareTag("Player") && !kilitliMi)
        {
            oyuncuKapiEtkilesimi = true;
            sonrakiOdaDugmesi.SetActive(true);

        }
        else if (other.CompareTag("Player") && kilitliMi)
        {
            kapýKilitliIconu.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            sonrakiOdaDugmesi.SetActive(false);
            kapýKilitliIconu.SetActive(false);
        }
    }

    // Düþmanlar temizlenince bu fonksiyonu çaðýr
    public void KilidiAc()
    {
        kilitliMi = false;
        // Kapý açýlma sprite'ý veya animasyonu buraya eklenebilir
    }
}
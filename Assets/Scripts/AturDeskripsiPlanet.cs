using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gère l'affichage du panneau de détail d'une planète détectée en réalité augmentée :
/// nom en haut de l'écran, panneau de description, et son associé à chaque planète.
/// Le panneau et le son ne s'activent qu'au clic sur le bouton (comportement "bascule"),
/// et se réinitialisent automatiquement dès qu'une planète différente est détectée.
/// </summary>
public class AturDeskripsiPlanet : MonoBehaviour
{
    [Header("Suivi des marqueurs détectés")]
    [SerializeField] private int jmlMarker;

    private bool[] isMarker;
    private GameObject planet;
    private int hitungMarker;

    [Header("Éléments UI principaux")]
    [Tooltip("Texte affichant le nom de la planète en haut de l'écran.")]
    [SerializeField] private Text txNamaPlanetAtas;

    [Tooltip("Panneau contenant toute la description et les faits détaillés de la planète.")]
    [SerializeField] private GameObject panelDetailPlanet;

    [Header("Textes à l'intérieur du panneau de détail")]
    [SerializeField] private Text txDeskr;
    [SerializeField] private Text txInfoDiameter;
    [SerializeField] private Text txInfoSuhu;
    [SerializeField] private Text txInfoLamaPutar;
    [SerializeField] private Text txInfoBulan;
    [SerializeField] private Image uiImageDisplayKartu;

    [Header("Son")]
    [Tooltip("Lecteur audio unique utilisé pour jouer le son de la planète actuellement détectée.")]
    [SerializeField] private AudioSource audioSource;

    /// <summary>
    /// État actuel d'affichage voulu pour le panneau : true = visible, false = caché.
    /// Contrôlé par le clic sur le bouton, et remis à false dès qu'une nouvelle planète est détectée.
    /// </summary>
    private bool tampilkanPanelDetailPreference = false;

    private void Start()
    {
        isMarker = new bool[jmlMarker];

        if (txNamaPlanetAtas != null) txNamaPlanetAtas.gameObject.SetActive(false);
        if (panelDetailPlanet != null) panelDetailPlanet.SetActive(false);
    }

    /// <summary>Appelée par Vuforia quand un marqueur est détecté.</summary>
    public void SetMarkerOn(int indexMarker)
    {
        if (indexMarker < 0 || indexMarker >= isMarker.Length) return;

        if (!isMarker[indexMarker])
        {
            isMarker[indexMarker] = true;
            hitungMarker++;
        }
    }

    /// <summary>Appelée par Vuforia quand un marqueur est perdu.</summary>
    public void SetMarkerOff(int indexMarker)
    {
        if (indexMarker < 0 || indexMarker >= isMarker.Length) return;

        if (isMarker[indexMarker])
        {
            isMarker[indexMarker] = false;
            hitungMarker--;
            if (hitungMarker < 0) hitungMarker = 0;
        }
    }

    /// <summary>
    /// Définit la planète actuellement détectée. Si c'est une planète différente de la précédente,
    /// le panneau est remis à l'état caché et le son en cours est arrêté : il faudra
    /// recliquer sur le bouton pour afficher sa description et jouer son son.
    /// </summary>
    public void SetPlanet(GameObject planetDariAR)
    {
        bool estUneNouvellePlanete = this.planet != planetDariAR;

        if (estUneNouvellePlanete)
        {
            tampilkanPanelDetailPreference = false;

            if (panelDetailPlanet != null)
            {
                panelDetailPlanet.SetActive(false);
            }

            if (audioSource != null)
            {
                audioSource.Stop();
            }
        }

        this.planet = planetDariAR;
    }

    /// <summary>Affiche ou masque le nom et le panneau selon l'état de détection et la préférence actuelle.</summary>
    private void SetUI(bool markerDetecte)
    {
        if (txNamaPlanetAtas != null)
        {
            txNamaPlanetAtas.gameObject.SetActive(markerDetecte);
        }

        if (panelDetailPlanet != null)
        {
            bool doitAfficherPanel = markerDetecte && tampilkanPanelDetailPreference;
            panelDetailPlanet.SetActive(doitAfficherPanel);
        }
    }

    /// <summary>
    /// Appelée par le clic sur le bouton. Fonctionne comme une bascule (toggle) :
    /// - Si le panneau est caché → l'affiche et joue le son de la planète actuelle.
    /// - Si le panneau est visible → le cache et arrête le son.
    /// </summary>
    public void TombolTutup()
    {
        if (panelDetailPlanet == null || hitungMarker <= 0 || planet == null) return;

        tampilkanPanelDetailPreference = !tampilkanPanelDetailPreference;
        panelDetailPlanet.SetActive(tampilkanPanelDetailPreference);

        if (audioSource == null) return;

        if (tampilkanPanelDetailPreference)
        {
            JouerSonDeLaPlaneteActuelle();
        }
        else
        {
            audioSource.Stop();
        }
    }

    /// <summary>Joue le clip audio propre à la planète actuellement détectée, s'il en existe un.</summary>
    private void JouerSonDeLaPlaneteActuelle()
    {
        Planet planetData = planet.GetComponent<Planet>();

        if (planetData != null && planetData.GetSonPlanet() != null)
        {
            audioSource.clip = planetData.GetSonPlanet();
            audioSource.Play();
        }
    }

    private void Update()
    {
        if (hitungMarker == 0)
        {
            SetUI(false);
            return;
        }

        if (planet == null)
        {
            SetUI(false);
            return;
        }

        SetUI(true);

        Planet planetData = planet.GetComponent<Planet>();
        if (planetData == null) return;

        if (txNamaPlanetAtas != null) txNamaPlanetAtas.text = planetData.GetNama();
        if (txDeskr != null) txDeskr.text = planetData.GetDeskripsi();
        if (txInfoDiameter != null) txInfoDiameter.text = planetData.GetInfoDiameter();
        if (txInfoSuhu != null) txInfoSuhu.text = planetData.GetInfoSuhuPermukaan();
        if (txInfoLamaPutar != null) txInfoLamaPutar.text = planetData.GetLamaBerputar();
        if (txInfoBulan != null) txInfoBulan.text = planetData.GetJumlahBulan();
        if (uiImageDisplayKartu != null) uiImageDisplayKartu.sprite = planetData.GetGambarKartuPlanet2D();
    }
}
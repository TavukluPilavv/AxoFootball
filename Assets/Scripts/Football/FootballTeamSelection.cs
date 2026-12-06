using UnityEngine;
using UnityEngine.UI;

namespace AxoFootball
{
    public class FootballTeamSelection : MonoBehaviour
    {
        [Header("Team roots")]
        [SerializeField] private GameObject homeTeamRoot;
        [SerializeField] private GameObject awayTeamRoot;
        [SerializeField] private GameObject selectionPanel;
        [SerializeField] private Text selectedTeamLabel;
        [SerializeField] private string homeTeamName = "AXO BLUE FC";
        [SerializeField] private string awayTeamName = "AXO PURPLE FC";

        public string HomeTeamName => homeTeamName;\n        public string AwayTeamName => awayTeamName;\n        public string SelectedTeam { get; private set; }
        public bool HasSelectedTeam => !string.IsNullOrEmpty(SelectedTeam);

        private void Start()
        {
            if (homeTeamRoot != null) homeTeamRoot.SetActive(false);
            if (awayTeamRoot != null) awayTeamRoot.SetActive(false);
            if (selectionPanel != null) selectionPanel.SetActive(true);
            UpdateLabel("TAKIMINI SEÇ");
        }

        public void SelectHomeTeam() { SelectTeam(true); }
        public void SelectAwayTeam() { SelectTeam(false); }

        private void SelectTeam(bool home)
        {
            SelectedTeam = home ? homeTeamName : awayTeamName;
            if (homeTeamRoot != null) homeTeamRoot.SetActive(home);
            if (awayTeamRoot != null) awayTeamRoot.SetActive(!home);
            if (selectionPanel != null) selectionPanel.SetActive(false);
            UpdateLabel(SelectedTeam);
        }

        public void ShowSelection()
        {
            if (selectionPanel != null) selectionPanel.SetActive(true);
        }

        private void UpdateLabel(string value)
        {
            if (selectedTeamLabel != null) selectedTeamLabel.text = value;
        }
    }
}

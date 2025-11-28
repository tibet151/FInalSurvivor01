using TMPro;
using UnityEngine;

public class PlayerStatusUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject statusPanel;
    public TMP_Text nameText;
    public TMP_Text hpText;
    public TMP_Text damageText;
    public TMP_Text defenseText;
    public TMP_Text scoreText;
    public TMP_Text activeSkillText;

    private Player player;
    private SkillBook skillBook;

    void Start()
    {
        player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            skillBook = player.GetComponent<SkillBook>();
        }

        if (statusPanel != null)
        {
            statusPanel.SetActive(false); // start hidden
        }
    }

    void Update()
    {
        // Toggle panel with Tab key, only if panel exists
        if (Input.GetKeyDown(KeyCode.Tab) && statusPanel != null)
        {
            statusPanel.SetActive(!statusPanel.activeSelf);
        }

        // Update stats only if panel is active and player exists
        if (statusPanel != null && statusPanel.activeSelf && player != null)
        {
            UpdateStatus();
        }
    }

    public void UpdateStatus()
    {
        if (player == null) return;

        int currentHP = Mathf.Clamp(player.health, 0, player.maxHealth);

        if (nameText != null) nameText.text = $"Name: {player.Name}";
        if (hpText != null) hpText.text = $"HP: {currentHP} / {player.maxHealth}";
        if (damageText != null) damageText.text = $"Damage: {player.Damage}";
        if (defenseText != null) defenseText.text = $"Defense: {player.Deffent}";
        if (scoreText != null) scoreText.text = $"Score: {GameManager.Instance.currentScore}";

        string activeSkills = "";
        if (skillBook != null)
        {
            foreach (var skill in skillBook.skillsSet)
            {
                if (skill.timer > 0)
                {
                    activeSkills += $"{skill.skillName} ({skill.timer:F1}s)\n";
                }
            }
        }

        if (activeSkillText != null)
        {
            activeSkillText.text = string.IsNullOrEmpty(activeSkills) ? "No active skills" : activeSkills;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class RelicUI : MonoBehaviour
{
    [SerializeField] private RelicIconUI relicIconPrefab;
    [SerializeField] private Transform iconContainer;
    [SerializeField] private RelicManager relicManager;

    private readonly List<RelicIconUI> icons = new();

    private RunManager run;

    private void Start()
    {
        Bind();
    }

    private void OnEnable()
    {
        Bind();
    }

    private void Bind()
    {
        if (run != null)
            return;

        run = RunManager.Instance;

        if (run == null)
            return;

        run.OnRelicsChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (run != null)
            run.OnRelicsChanged -= Refresh;

        run = null;
    }

    private void Refresh()
    {
        if (run == null)
            return;

        IReadOnlyList<RelicInstance> relics = run.Relics;

        for (int i = 0; i < relics.Count; i++)
        {
            if (i >= icons.Count)
            {
                RelicIconUI newIcon = Instantiate(
                    relicIconPrefab,
                    iconContainer
                );

                icons.Add(newIcon);
            }

            RelicIconUI icon = icons[i];

            icon.gameObject.SetActive(true);

            icon.Initialize(
                relics[i],
                HandleRelicClicked
            );
        }

        for (int i = relics.Count; i < icons.Count; i++)
        {
            icons[i].gameObject.SetActive(false);
        }
    }

    private void HandleRelicClicked(RelicInstance relic)
    {
        if (relicManager == null)
            return;

        relicManager.ActivateRelic(relic);
    }
}
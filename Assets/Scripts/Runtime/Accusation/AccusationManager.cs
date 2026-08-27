using Runtime.Accusation;
using Runtime.Core;
using Runtime.Inventory;
using System.Collections.Generic;
using UnityEngine;

public class AccusationManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int m_MinEvidenceRequired = 3;
    [SerializeField] private List<SuspectSO> m_AllSuspects = new();

    public List<SuspectSO> AllSuspects => m_AllSuspects;
    public int MinEvidenceRequired => m_MinEvidenceRequired;

    [Header("References")]
    [SerializeField] private GameManager m_GameManager;
    [SerializeField] private NotebookHolder m_NotebookHolder;

    private readonly Dictionary<SuspectSO, List<ItemDataSO>> _linkedEvidence = new();
    private readonly HashSet<SuspectSO> _accusedPool = new();
    private readonly HashSet<SuspectSO> _possiblePool = new();

    private void Start()
    {
        foreach (var suspect in m_AllSuspects)
        {
            _possiblePool.Add(suspect);
            _linkedEvidence[suspect] = new List<ItemDataSO>();
        }
    }

    public bool IsAccused(SuspectSO suspect) => _accusedPool.Contains(suspect);

    public IReadOnlyList<ItemDataSO> GetLinkedEvidence(SuspectSO suspect)
    {
        if (_linkedEvidence.TryGetValue(suspect, out List<ItemDataSO> list))
        {
            return list;
        }
        return System.Array.Empty<ItemDataSO>();
    }

    public bool TryLinkEvidence(SuspectSO suspect, ItemDataSO note)
    {
        if (!m_NotebookHolder.ContainsNote(note)) return false;

        List<ItemDataSO> list = _linkedEvidence[suspect];
        if (!list.Contains(note))
        {
            list.Add(note);
            return true;
        }
        return false;
    }

    public void UnlinkEvidence(SuspectSO suspect, ItemDataSO note)
    {
        if (_linkedEvidence.ContainsKey(suspect))
        {
            _linkedEvidence[suspect].Remove(note);

            if (_linkedEvidence[suspect].Count < m_MinEvidenceRequired && _accusedPool.Contains(suspect))
            {
                MoveToPossiblePool(suspect);
            }
        }
    }

    public bool MoveToAccusedPool(SuspectSO suspect)
    {
        if (_linkedEvidence[suspect].Count < m_MinEvidenceRequired)
        {
            Debug.LogWarning($"{suspect.SuspectName} needs at least " +
                $"{m_MinEvidenceRequired} linked pieces of evidence to be accused!");
            return false;
        }

        _possiblePool.Remove(suspect);
        _accusedPool.Add(suspect);
        return true;
    }

    public void MoveToPossiblePool(SuspectSO suspect)
    {
        _accusedPool.Remove(suspect);
        _possiblePool.Add(suspect);
    }

    public void SubmitAccusation()
    {
        if (_accusedPool.Count == 0)
        {
            Debug.LogWarning("Cannot accuse: No suspects selected in the lower box.");
            return;
        }

        foreach (var suspect in m_AllSuspects)
        {
            bool isAccused = _accusedPool.Contains(suspect);

            if (suspect.IsGuilty != isAccused)
            {
                m_GameManager.LoseGame("You accused the wrong person or let the killer escape!");
                return;
            }

            if (isAccused)
            {
                int correctEvidenceCount = 0;
                foreach (var note in _linkedEvidence[suspect])
                {
                    if (suspect.ValidEvidence.Contains(note))
                        correctEvidenceCount++;
                }

                if (correctEvidenceCount < m_MinEvidenceRequired)
                {
                    m_GameManager.LoseGame("Your evidence didn't stand up in court!");
                    return;
                }
            }
        }

        m_GameManager.WinGame("You successfully identified the killer with sound evidence!");
    }

    public int GetLinkedEvidenceCount(SuspectSO suspect)
    {
        if (_linkedEvidence.TryGetValue(suspect, out List<ItemDataSO> list))
        {
            return list.Count;
        }
        return 0;
    }
}
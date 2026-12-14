using UnityEngine;
using UnityEngine.Events;

public class LeverPuzzleManager : MonoBehaviour
{
    [Header("Vedä tähän kaikki 5 vipuobjektia vasemmalta oikealle")]
    public AnimateLever[] leverObjects;

    [Header("Vipujen nykyiset tilat (Peli täyttää nämä itse alussa)")]
    public bool[] leverStates;

    [Header("Oikea ratkaisu (kuvan mukaan: ylös, alas, alas, ylös, alas)")]
    private readonly bool[] correctSolution = { true, false, false, true, false };

    [Header("Tapahtuma, kun puzzle ratkeaa")]
    public UnityEvent onPuzzleSolved;

    private bool isSolved = false;

    private void Start()
    {
        leverStates = new bool[leverObjects.Length];

        bool isSolutionAtStart = true;
        while (isSolutionAtStart)
        {
            for (int i = 0; i < leverObjects.Length; i++)
            {
                leverStates[i] = Random.value > 0.5f;
            }

            isSolutionAtStart = true;
            for (int i = 0; i < correctSolution.Length; i++)
            {
                if (leverStates[i] != correctSolution[i])
                {
                    isSolutionAtStart = false;
                    break;
                }
            }
        }

        for (int i = 0; i < leverObjects.Length; i++)
        {
            if (leverObjects[i] == null) continue;
            leverObjects[i].SetInitialState(leverStates[i]);
        }
    }

    public void ToggleLever(int leverIndex)
    {
        if (isSolved) return;
        if (leverIndex < 0 || leverIndex >= leverStates.Length) return;

        leverStates[leverIndex] = !leverStates[leverIndex];

        if (leverObjects[leverIndex] != null)
        {
            leverObjects[leverIndex].ForceLeverVisualState(leverStates[leverIndex]);
        }

        CheckSolution();
    }

    private void CheckSolution()
    {
        if (isSolved) return;

        for (int i = 0; i < correctSolution.Length; i++)
        {
            if (leverStates[i] != correctSolution[i])
            {
                return;
            }
        }

        isSolved = true;
        Debug.Log("Puzzle ratkaistu!");

        if (onPuzzleSolved != null)
        {
            onPuzzleSolved.Invoke();
        }
    }
}

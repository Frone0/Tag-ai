using UnityEngine;

public class GenerationControl : MonoBehaviour
{
    public int GenerationCount;
    public int CurrentGenerationCount;
    public int GenerationNum;

    [SerializeField] GameObject Runner;
    [SerializeField] GameObject Tagger;
    [SerializeField] Transform FirstSpawn;
    [SerializeField] Transform SecondSpawn;
    LearnManager LM;
    DataManager DM;

     public enum TypeOfMutation
    {
        Default, LitleMutation, MediumMutation, BigMutation, CrossMutation, MidMutation,Exact,Top
    }
     
    void Start()
    {
        LM = this.gameObject.GetComponent<LearnManager>();
        DM = this.gameObject.GetComponent<DataManager>();


        CurrentGenerationCount = GenerationCount;
          StartNewGeneration();
    }

    public void FinishedOne()
    {
        CurrentGenerationCount--;

        if (CurrentGenerationCount == 0)
        {
            CurrentGenerationCount = GenerationCount;
            LM.RaceFinished();
            GenerationNum++;
        }

        StartNewGeneration();
    }
    RunnerAI ra;
    TaggerAI ta;
    void StartNewGeneration()
    {
        if(ra != null && ta != null)
        {
            ra.Deactivate();
            ta.Deactivate();
        }
        DM.time = 0;
        ra = Instantiate(Runner, FirstSpawn.position, transform.rotation).GetComponent<RunnerAI>();
        ra.ManagersLink = this.gameObject;
        DM.Runner = ra.gameObject.transform;
        ta = Instantiate(Tagger, SecondSpawn.position, transform.rotation).GetComponent<TaggerAI>();
        ta.ManagersLink = this.gameObject;
        DM.Tagger = ta.gameObject.transform;

        if (GenerationNum > 0 && GenerationNum < 10)
        {

            if (CurrentGenerationCount > 30)
            {
                ra.Type = TypeOfMutation.Default;
                ta.Type = TypeOfMutation.Default;
            }
            else if (CurrentGenerationCount > 25)
            {
                ra.Type = TypeOfMutation.LitleMutation;
                ta.Type = TypeOfMutation.LitleMutation;
            }
            else if (CurrentGenerationCount > 15)
            {
                ra.Type = TypeOfMutation.MediumMutation;
                ta.Type = TypeOfMutation.MediumMutation;
            }
            else if (CurrentGenerationCount > 10)
            {
                ra.Type = TypeOfMutation.BigMutation;
                ta.Type = TypeOfMutation.BigMutation;
            }
            else if (CurrentGenerationCount > 3)
            {
                ra.Type = TypeOfMutation.CrossMutation;
                ta.Type = TypeOfMutation.CrossMutation;
            }
            else if (CurrentGenerationCount > 2)
            {
                ra.Type = TypeOfMutation.MidMutation;
                ta.Type = TypeOfMutation.MidMutation;
            }
            else if (CurrentGenerationCount > 0)
            {
                ra.Type = TypeOfMutation.Exact;
                ta.Type = TypeOfMutation.Exact;
            }
        }
        else if (GenerationNum == 0)
        {
            ra.Type = TypeOfMutation.Default;
            ta.Type = TypeOfMutation.Default;
        }
        else if(GenerationNum > 9)
        {
            ra.Type = TypeOfMutation.Top;
            ta.Type = TypeOfMutation.Top;
        }
    }
}

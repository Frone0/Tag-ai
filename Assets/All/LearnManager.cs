using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class Weights
{
    public float[] WeightsForce = new float[22];
    public float[] WeightsAngle = new float[22];
    public float[] WeightsJump = new float[22];
}

public class LearnManager : MonoBehaviour
{
    public List<RunnerAI> Runners = new List<RunnerAI>();
    public List<TaggerAI> Taggers = new List<TaggerAI>();

    public float[] BestWeightsForceRunner = new float[22];
    public float[] BestWeightsAngleRunner = new float[22];
    public float[] BestWeightsJumpRunner  = new float[22];

    public float[] BestWeightsForce2Runner = new float[22];
    public float[] BestWeightsAngle2Runner = new float[22];
    public float[] BestWeightsJump2Runner  = new float[22];

    public float[] BestWeightsForceTagger = new float[22];
    public float[] BestWeightsAngleTagger = new float[22];
    public float[] BestWeightsJumpTagger  = new float[22];

    public float[] BestWeightsForce2Tagger = new float[22];
    public float[] BestWeightsAngle2Tagger = new float[22];
    public float[] BestWeightsJump2Tagger  = new float[22];

    public Weights TopRunner;
    public Weights TopTagger;

    [SerializeField] float BestScore1;
    [SerializeField] float BestScore2;

    void Start()
    {
        TopRunner = new Weights();
        TopTagger = new Weights();
    }

    public void RaceFinished()
    {
        // --- RUNNERS ---
        if (Runners.Count == 0 || Taggers.Count == 0) return;

        Runners.Sort((a, b) => b.Score.CompareTo(a.Score));

        RunnerAI Best = Runners[0];
        Array.Copy(Best.WeightsForce, BestWeightsForceRunner, 22);
        Array.Copy(Best.WeightsAngle, BestWeightsAngleRunner, 22);
        Array.Copy(Best.WeightsJump,  BestWeightsJumpRunner,  22);

        if (Best.Score > BestScore1)
        {
            BestScore1 = Best.Score;
            Array.Copy(Best.WeightsForce, TopRunner.WeightsForce, 22);
            Array.Copy(Best.WeightsAngle, TopRunner.WeightsAngle, 22);
            Array.Copy(Best.WeightsJump,  TopRunner.WeightsJump,  22);
        }

        RunnerAI Best2 = Runners[UnityEngine.Random.Range(1, 4)];
        Array.Copy(Best2.WeightsForce, BestWeightsForce2Runner, 22);
        Array.Copy(Best2.WeightsAngle, BestWeightsAngle2Runner, 22);
        Array.Copy(Best2.WeightsJump,  BestWeightsJump2Runner,  22);

        foreach (RunnerAI runner in Runners)
            runner.SelfDestroy();


        // --- TAGGERS ---
        Taggers.Sort((a, b) => b.Score.CompareTo(a.Score));

        TaggerAI BestTagger = Taggers[0];
        Array.Copy(BestTagger.WeightsForce, BestWeightsForceTagger, 22);
        Array.Copy(BestTagger.WeightsAngle, BestWeightsAngleTagger, 22);
        Array.Copy(BestTagger.WeightsJump,  BestWeightsJumpTagger,  22);

        if (BestTagger.Score > BestScore2)
        {
            BestScore2 = BestTagger.Score;
            Array.Copy(BestTagger.WeightsForce, TopTagger.WeightsForce, 22);
            Array.Copy(BestTagger.WeightsAngle, TopTagger.WeightsAngle, 22);
            Array.Copy(BestTagger.WeightsJump,  TopTagger.WeightsJump,  22);
        }

        TaggerAI Best2Tagger = Taggers[UnityEngine.Random.Range(1, 4)];
        Array.Copy(Best2Tagger.WeightsForce, BestWeightsForce2Tagger, 22);
        Array.Copy(Best2Tagger.WeightsAngle, BestWeightsAngle2Tagger, 22);
        Array.Copy(Best2Tagger.WeightsJump,  BestWeightsJump2Tagger,  22);

        foreach (TaggerAI tagger in Taggers)
            tagger.SelfDestroy();

        Runners.Clear();
        Taggers.Clear();
    }
}

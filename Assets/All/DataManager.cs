using UnityEngine;



public class DataManager : MonoBehaviour
{
    public float DistanceBetweenNormal;
    public float NormalDistanceBetweenX;
    public float NormalDistanceBetweenY;
    public float NormalDistanceBetweenZ;

    public Vector3 AngleForTagger;
    public Vector3 AngleForRunner;

    public Transform Tagger;
    public Transform Runner;

    [SerializeField] float TimeSpeed = 1;

   

    public float time;
 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Time.timeScale = TimeSpeed;

        time += Time.deltaTime;
        NormalDistanceBetweenX = Mathf.Abs(Tagger.position.x - Runner.position.x) / 18;
        NormalDistanceBetweenY = Mathf.Abs(Tagger.position.y - Runner.position.y) / 3;
        NormalDistanceBetweenZ = Mathf.Abs(Tagger.position.z - Runner.position.z) / 18;

        DistanceBetweenNormal = Vector3.Distance(Tagger.position, Runner.position) / 26f;

        AngleForTagger = (Tagger.position - Runner.position).normalized;
        AngleForRunner = (Runner.position - Tagger.position).normalized;

    }
}

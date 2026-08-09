using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

public class RunnerAI : MonoBehaviour
{
    public float[] WeightsForce = new float[22];
    public float[] WeightsAngle = new float[22];
    public float[] WeightsJump = new float[22];
    public float[] EnteredData = new float[22];

    float[] angles = {
    0f, 18f, 36f, 54f, 72f, 90f, 108f, 126f, 144f, 162f,
    180f
    };


    [SerializeField] float speed = 0.1f;
    [SerializeField] float maxSpeed;

    DataManager DM;
    GenerationControl GC;
    public LearnManager LM;

     public GameObject ManagersLink;

    float timer;
    float interval = 0.1f;

    int SeeRunner;

    public float Score;
    Rigidbody rb;

    public GenerationControl.TypeOfMutation Type;
    void Start()
    {
         DM = ManagersLink.GetComponent<DataManager>();
        LM = ManagersLink.GetComponent<LearnManager>();
        GC = ManagersLink.GetComponent<GenerationControl>();
 
 
        rb = GetComponent<Rigidbody>();

        switch (Type)
        {
            case GenerationControl.TypeOfMutation.Default:
                for (int i = 0; i < WeightsForce.Length; i++)
                {
                    WeightsForce[i] = Random.Range(-1f, 1f);
                    WeightsAngle[i] = Random.Range(-1f, 1f);
                    WeightsJump[i] = Random.Range(-1f, 1f);
                }
                break;
            case GenerationControl.TypeOfMutation.LitleMutation:
                for (int i = 0; i < WeightsForce.Length; i++)
                {
                    WeightsForce[i] = LM.BestWeightsForceRunner[i] + Random.Range(-0.05f,0.05f);
                    WeightsAngle[i] = LM.BestWeightsAngleRunner[i] + Random.Range(-0.05f, 0.05f);
                    WeightsJump[i] = LM.BestWeightsJumpRunner[i]  + Random.Range(-0.05f, 0.05f);
                }
                break;
            case GenerationControl.TypeOfMutation.MediumMutation:
                for (int i = 0; i < WeightsForce.Length; i++)
                {
                    WeightsForce[i] = LM.BestWeightsForceRunner[i] + Random.Range(-0.2f,0.2f);
                    WeightsAngle[i] = LM.BestWeightsAngleRunner[i] + Random.Range(-0.2f, 0.2f);
                    WeightsJump[i] = LM.BestWeightsJumpRunner[i]  + Random.Range(-0.2f, 0.2f);
                }
                break;
            case GenerationControl.TypeOfMutation.BigMutation:
                for (int i = 0; i < WeightsForce.Length; i++)
                {
                    WeightsForce[i] = LM.BestWeightsForceRunner[i] + Random.Range(-0.3f,0.3f);
                    WeightsAngle[i] = LM.BestWeightsAngleRunner[i] + Random.Range(-0.3f, 0.3f);
                    WeightsJump[i] = LM.BestWeightsJumpRunner[i]  + Random.Range(-0.3f, 0.3f);
                }
                break;
            case GenerationControl.TypeOfMutation.CrossMutation:
                for (int i = 0; i < WeightsForce.Length; i++)
                {
                    WeightsForce[i] = Random.Range(0,2) == 0 ? LM.BestWeightsForceRunner[i] : LM.BestWeightsForce2Runner[i];
                    WeightsAngle[i] = Random.Range(0,2) == 0 ? LM.BestWeightsAngleRunner[i] : LM.BestWeightsAngle2Runner[i];
                    WeightsJump[i]  = Random.Range(0,2) == 0 ? LM.BestWeightsJumpRunner[i] : LM.BestWeightsJump2Runner[i];
                }
                break;
            case GenerationControl.TypeOfMutation.MidMutation:
                for (int i = 0; i < WeightsForce.Length; i++)
                {
                    WeightsForce[i] = (LM.BestWeightsForceRunner[i] + LM.BestWeightsForce2Runner[i]) / 2;
                    WeightsAngle[i] = (LM.BestWeightsAngleRunner[i] + LM.BestWeightsAngle2Runner[i]) / 2;
                     WeightsJump[i] = (LM.BestWeightsJumpRunner[i] + LM.BestWeightsJump2Runner[i]) / 2;
                }
                break;
            case GenerationControl.TypeOfMutation.Exact:
                for (int i = 0; i < WeightsForce.Length; i++)
                {
                    WeightsForce[i] = LM.BestWeightsForceRunner[i];
                    WeightsAngle[i] = LM.BestWeightsAngleRunner[i];
                    WeightsJump[i]  = LM.BestWeightsJumpRunner[i];
                }
                break;
                         case GenerationControl.TypeOfMutation.Top:
                for (int i = 0; i < WeightsForce.Length; i++)
                {
                    WeightsForce[i] = LM.TopRunner.WeightsForce[i];
                    WeightsAngle[i] = LM.TopRunner.WeightsAngle[i];
                    WeightsJump[i] =  LM.TopRunner.WeightsJump[i];

                }
                break;
        }
    }

    [SerializeField] float firstOut;
    [SerializeField] float SecondOut;
    [SerializeField] float ThirtOut;

    [SerializeField] bool Jumped;

     float lastdistance;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;


        if (timer >= interval)
        {
            Scan();

            timer = 0;
        }

        EnteredData[11] = speed / maxSpeed;
        EnteredData[12] = transform.eulerAngles.z / 360f;
        if (SeeRunner == 1)
        {
            EnteredData[13] = DM.DistanceBetweenNormal;
            EnteredData[14] = DM.NormalDistanceBetweenX;
            EnteredData[15] = DM.NormalDistanceBetweenY;
            EnteredData[16] = DM.NormalDistanceBetweenZ;
          
        }
        else if (DM.DistanceBetweenNormal == 0)
        {
            EnteredData[13] = 1;
            EnteredData[14] = 1;
            EnteredData[15] = 1;
            EnteredData[16] = 1;
           
        }
         EnteredData[17] = DM.AngleForRunner.x;
            EnteredData[19] = DM.AngleForRunner.y;
            EnteredData[20] = DM.AngleForRunner.z;

        EnteredData[18] = SeeRunner;
      

        firstOut = NeironSpeed();
        SecondOut = NeironAngle();
        ThirtOut = NeironJump();

        Move(firstOut);
        Rotate(SecondOut);
        Jump(ThirtOut);

        Score += (DM.DistanceBetweenNormal - lastdistance) * 10;
          Score += 0.001f;

        lastdistance = DM.DistanceBetweenNormal;


        if (DM.time > 30)
        {
            TimerEnded();
        }

    }
    
    void FixedUpdate()
    {
         Vector3 move = transform.forward * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);
    }

    void Move(float force)
    {
        if (force > 0)
        {
            if (speed < maxSpeed)
            {
                speed += 0.05f * force;
            }

        }
        else
        {
            if (speed > 0)
                speed += 0.05f * force;
            if (speed < 0)
                speed = 0;

        }
    }

    void Rotate(float angle)
    {
        Quaternion turn = Quaternion.Euler(0f, angle * 100f * Time.deltaTime, 0f);
        rb.MoveRotation(rb.rotation * turn);
    }

    void Jump(float jump)
    {
        bool CanJump;
        CanJump = IsGrounded();


        if (jump > 0 && CanJump && !Jumped)
        {
            rb.AddForce(new Vector3(0, 5, 0), ForceMode.Impulse);
            CanJump = false;
            Jumped = true;

            StartCoroutine(JumpCooldown());
        }
    }

    IEnumerator JumpCooldown()
    {
        yield return new WaitForSeconds(0.5f);
        Jumped = false;

    }
    bool IsGrounded()
    {
        Debug.DrawRay(transform.position, Vector3.down * 1, Color.red, interval);
        float distanceToGround = 1; // Настрой под свой объект
        return  Physics.Raycast(transform.position, Vector3.down, distanceToGround + 0.1f);
     }

    float resultSp;
    float resultAn;
    float resultJp;
    float NeironSpeed()
    {
        resultSp = 0;
        for (int i = 0; i < EnteredData.Length; i++)
        {
            resultSp += EnteredData[i] * WeightsForce[i];
        }

        return Tanh(resultSp);
    }

    float NeironAngle()
    {
        resultAn = 0;
        for (int i = 0; i < EnteredData.Length; i++)
        {
            resultAn += EnteredData[i] * WeightsAngle[i];
        }

        return Tanh(resultAn);
    }

    float NeironJump()
    {
        resultJp = 0;
        for (int i = 0; i < EnteredData.Length; i++)
        {
            resultJp += EnteredData[i] * WeightsJump[i];
        }

        return Tanh(resultJp);
    }

     float Tanh(float x)
    {
        float e2x = Mathf.Exp(2f * x);
        return (e2x - 1f) / (e2x + 1f);
    }

    void Scan()
    {
        SeeRunner = 0;
        for (int i = 0; i < angles.Length; i++)
        {
            // Направление в мировом пространстве (вращаем вокруг Y)
            Vector3 direction = Quaternion.Euler(0, angles[i], 0) * transform.forward;

            Ray ray = new Ray(transform.position, direction);
            RaycastHit hit;

            // Луч длиной 8 метров
            bool hitSomething = Physics.Raycast(ray, out hit, 10f);

            // Визуализация луча
            Color rayColor = hitSomething ? Color.red : Color.green;
            Debug.DrawRay(transform.position, direction * 10f, rayColor, interval);

            if (hitSomething && hit.collider.gameObject.tag == "Tagger")
            {
                SeeRunner = 1;
            }

            // Записываем нормализованное расстояние
            EnteredData[i] = hitSomething ? hit.distance / 10f : 1f;
        }

    }

    public void Collision()
    {
        Score -= 100;
        GC.FinishedOne();
    }

    void TimerEnded()
    {
        Score += 100; 
        GC.FinishedOne();
    }

     public void Deactivate()
    {
        LM.Runners.Add(this);
        gameObject.SetActive(false);
    }
    public void SelfDestroy()
    {
        Destroy(gameObject);
    }

}
